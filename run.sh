#!/usr/bin/env bash
# Run Portal Panel locally without Docker: the API (dotnet) and the frontend (Vite) together.
#
#   ./run.sh            start both; if they are already running (or the ports are taken), stop them first
#   ./run.sh stop       stop both
#   ./run.sh status     show what is running
#   ./run.sh logs       follow both logs (Ctrl+C stops following, not the apps)
#
# Needs: .NET 11 SDK, Node 20+, and MySQL reachable with the connection string in Api/appsettings.json
# (override with ConnectionStrings__DefaultConnection=...). Ports: API_PORT (5039), WEB_PORT (5173).
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
RUN_DIR="$ROOT/.run"
API_PORT="${API_PORT:-5039}"
WEB_PORT="${WEB_PORT:-5173}"
API_URL="http://localhost:$API_PORT"
WEB_URL="http://localhost:$WEB_PORT"

bold=$'\e[1m'; green=$'\e[32m'; yellow=$'\e[33m'; red=$'\e[31m'; reset=$'\e[0m'
info() { echo "${bold}==>${reset} $*"; }
ok()   { echo "${green}✔${reset} $*"; }
warn() { echo "${yellow}!${reset} $*"; }
fail() { echo "${red}✘${reset} $*" >&2; exit 1; }

mkdir -p "$RUN_DIR"

# PIDs listening on a TCP port (only processes this user can see).
port_pids() {
  if command -v lsof >/dev/null; then
    lsof -t -iTCP:"$1" -sTCP:LISTEN 2>/dev/null | sort -u || true
  else
    ss -ltnpH "sport = :$1" 2>/dev/null | grep -o 'pid=[0-9]*' | cut -d= -f2 | sort -u || true
  fi
}

port_busy() { [ -n "$(port_pids "$1")" ]; }

# Stop one app: the process group we started (pid file), then anything still holding its port.
stop_app() {
  local name="$1" port="$2" pidfile="$RUN_DIR/$1.pid" stopped=0

  if [ -f "$pidfile" ]; then
    local pgid; pgid="$(cat "$pidfile")"
    if kill -0 -- "-$pgid" 2>/dev/null; then
      kill -TERM -- "-$pgid" 2>/dev/null || true
      stopped=1
    fi
    rm -f "$pidfile"
  fi

  local pids; pids="$(port_pids "$port")"
  if [ -n "$pids" ]; then
    for pid in $pids; do
      warn "$name: port $port is held by PID $pid ($(ps -o comm= -p "$pid" 2>/dev/null || echo '?')), stopping it"
      kill -TERM "$pid" 2>/dev/null || true
    done
    stopped=1
  fi

  # Give them 10s to exit cleanly, then force.
  for _ in $(seq 1 20); do port_busy "$port" || break; sleep 0.5; done
  if port_busy "$port"; then
    for pid in $(port_pids "$port"); do kill -KILL "$pid" 2>/dev/null || true; done
    sleep 1
  fi
  port_busy "$port" && fail "$name: could not free port $port"
  [ "$stopped" = 1 ] && ok "$name stopped" || true
}

stop_all() {
  stop_app web "$WEB_PORT"
  stop_app api "$API_PORT"
}

# Wait until a URL answers (any HTTP status), failing early if the app's process died.
wait_for() {
  local name="$1" url="$2" pidfile="$RUN_DIR/$1.pid" log="$RUN_DIR/$1.log" timeout="$3"
  for _ in $(seq 1 "$timeout"); do
    if curl -s -o /dev/null --max-time 2 "$url"; then return 0; fi
    if ! kill -0 -- "-$(cat "$pidfile")" 2>/dev/null; then
      echo; tail -n 30 "$log" >&2
      fail "$name exited during startup (full log: $log)"
    fi
    sleep 1
  done
  tail -n 30 "$log" >&2
  fail "$name did not answer at $url within ${timeout}s (full log: $log)"
}

# Start a command in its own process group (so stop can take down dotnet/npm and their children).
start_bg() {
  local name="$1"; shift
  setsid "$@" >"$RUN_DIR/$name.log" 2>&1 < /dev/null &
  echo $! > "$RUN_DIR/$name.pid"
}

check_prereqs() {
  command -v dotnet >/dev/null || fail "dotnet not found (install the .NET 11 SDK)"
  command -v npm >/dev/null || fail "npm not found (install Node 20+)"
  command -v curl >/dev/null || fail "curl not found"
  command -v setsid >/dev/null || fail "setsid not found (util-linux)"

  if [ -z "${ConnectionStrings__DefaultConnection:-}" ]; then
    # Default connection string points at localhost:3306.
    if ! (exec 3<>/dev/tcp/127.0.0.1/3306) 2>/dev/null; then
      warn "MySQL is not reachable on localhost:3306; the API will fail to start."
      warn "Start your MySQL, or use the Docker one: docker compose up -d db, then"
      warn "  ConnectionStrings__DefaultConnection='Server=localhost;Port=3307;Database=PortalPanelDb;User=root;Password=rootpassword;' ./run.sh"
    fi
  fi
  [ "$WEB_PORT" = 5173 ] || warn "The API's CORS policy only allows http://localhost:5173; WEB_PORT=$WEB_PORT will get CORS errors."
}

start_all() {
  check_prereqs

  if [ -f "$RUN_DIR/api.pid" ] || [ -f "$RUN_DIR/web.pid" ] || port_busy "$API_PORT" || port_busy "$WEB_PORT"; then
    info "Already running, restarting"
    stop_all
  fi

  info "Building the API"
  dotnet build "$ROOT/PortalPanel.sln" -nologo -v quiet >"$RUN_DIR/build.log" 2>&1 \
    || { tail -n 40 "$RUN_DIR/build.log" >&2; fail "Build failed (full log: $RUN_DIR/build.log)"; }

  if [ ! -d "$ROOT/web/node_modules" ] || [ "$ROOT/web/package-lock.json" -nt "$ROOT/web/node_modules/.package-lock.json" ]; then
    info "Installing frontend packages"
    (cd "$ROOT/web" && npm ci --no-audit --no-fund >"$RUN_DIR/npm.log" 2>&1) \
      || { tail -n 30 "$RUN_DIR/npm.log" >&2; fail "npm ci failed (full log: $RUN_DIR/npm.log)"; }
  fi
  [ -f "$ROOT/web/.env" ] || cp "$ROOT/web/.env.example" "$ROOT/web/.env"

  info "Starting the API on $API_URL (applies migrations and seeds on startup)"
  start_bg api env ASPNETCORE_ENVIRONMENT=Development ASPNETCORE_URLS="$API_URL" \
    dotnet run --no-build --no-launch-profile --project "$ROOT/Api"

  info "Starting the frontend on $WEB_URL"
  start_bg web env VITE_API_URL="$API_URL" \
    npm --prefix "$ROOT/web" run dev -- --port "$WEB_PORT" --strictPort

  wait_for api "$API_URL/api/roles" 120
  ok "API ready       $API_URL   (API docs: $API_URL/scalar)"
  wait_for web "$WEB_URL" 60
  ok "Frontend ready  $WEB_URL"
  echo
  echo "Logs: ./run.sh logs   (files in .run/)    Stop: ./run.sh stop"
}

status() {
  for app in api web; do
    local port url
    if [ "$app" = api ]; then port=$API_PORT; url=$API_URL; else port=$WEB_PORT; url=$WEB_URL; fi
    if port_busy "$port"; then ok "$app running on $url (PID $(port_pids "$port" | tr '\n' ' '))"
    else warn "$app not running"; fi
  done
}

case "${1:-start}" in
  start|restart) start_all ;;
  stop) stop_all ;;
  status) status ;;
  logs) tail -n 50 -F "$RUN_DIR/api.log" "$RUN_DIR/web.log" ;;
  -h|--help|help) sed -n '2,12p' "$0" ;;
  *) fail "Unknown command: $1 (use start, stop, status, logs)" ;;
esac
