using System.Globalization;
using System.Reflection;
using System.Text.Json;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Localization;

/// <summary>
/// <see cref="IStringLocalizer"/> backed by the JSON files in Resources/Localization
/// (embedded in this assembly, one file per culture: en.json, ar.json, ...).
/// Nested JSON objects become dotted keys: { "Auth": { "LoginSuccess": "..." } } is "Auth.LoginSuccess".
/// Lookup order: CultureInfo.CurrentUICulture, its parents (ar-EG, then ar), then <see cref="DefaultCulture"/>.
/// A key missing everywhere comes back as the key itself with ResourceNotFound set, and is logged.
/// </summary>
public sealed class JsonStringLocalizer : IStringLocalizer
{
    public const string DefaultCulture = "en";

    /// <summary>Embedded resource names start with this; the rest is "{culture}.json".</summary>
    private const string ResourcePrefix = "Localization.";

    private readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> _translations;
    private readonly ILogger<JsonStringLocalizer> _logger;

    public JsonStringLocalizer(ILogger<JsonStringLocalizer> logger)
    {
        _logger = logger;
        _translations = LoadTranslations();

        if (!_translations.ContainsKey(DefaultCulture))
            throw new InvalidOperationException($"Missing embedded translation file {ResourcePrefix}{DefaultCulture}.json.");
    }

    /// <summary>Cultures that have a translation file. Use it for the supported request cultures.</summary>
    public IReadOnlyCollection<string> AvailableCultures => _translations.Keys.ToArray();

    public LocalizedString this[string name]
    {
        get
        {
            var value = Find(name);
            return new LocalizedString(name, value ?? name, resourceNotFound: value is null);
        }
    }

    public LocalizedString this[string name, params object[] arguments]
    {
        get
        {
            var text = this[name];
            var formatted = string.Format(CultureInfo.CurrentCulture, text.Value, arguments);
            return new LocalizedString(name, formatted, text.ResourceNotFound);
        }
    }

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
    {
        var seen = new HashSet<string>();
        foreach (var culture in CultureChain(includeParentCultures))
        {
            if (!_translations.TryGetValue(culture, out var entries))
                continue;

            foreach (var (key, value) in entries)
            {
                if (seen.Add(key))
                    yield return new LocalizedString(key, value, resourceNotFound: false);
            }
        }
    }

    private string? Find(string key)
    {
        foreach (var culture in CultureChain(includeParentCultures: true))
        {
            if (_translations.TryGetValue(culture, out var entries) && entries.TryGetValue(key, out var value))
                return value;
        }

        // Debug, not warning: optional keys (field display names) are looked up and may be absent.
        _logger.LogDebug("No translation for key {Key} in culture {Culture}", key, CultureInfo.CurrentUICulture.Name);
        return null;
    }

    /// <summary>The current UI culture, then its parents, then the default culture.</summary>
    private static IEnumerable<string> CultureChain(bool includeParentCultures)
    {
        for (var culture = CultureInfo.CurrentUICulture;
             !string.IsNullOrEmpty(culture.Name);
             culture = culture.Parent)
        {
            yield return culture.Name;
            if (!includeParentCultures)
                yield break;
        }

        yield return DefaultCulture;
    }

    private static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> LoadTranslations()
    {
        var assembly = typeof(JsonStringLocalizer).Assembly;
        var translations = new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

        foreach (var resourceName in assembly.GetManifestResourceNames()
                     .Where(n => n.StartsWith(ResourcePrefix, StringComparison.Ordinal)
                                 && n.EndsWith(".json", StringComparison.OrdinalIgnoreCase)))
        {
            var culture = resourceName[ResourcePrefix.Length..^".json".Length];
            translations[culture] = ReadFile(assembly, resourceName);
        }

        return translations;
    }

    private static IReadOnlyDictionary<string, string> ReadFile(Assembly assembly, string resourceName)
    {
        using var stream = assembly.GetManifestResourceStream(resourceName)!;
        using var document = JsonDocument.Parse(stream, new JsonDocumentOptions
        {
            CommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        });

        var entries = new Dictionary<string, string>(StringComparer.Ordinal);
        Flatten(document.RootElement, prefix: null, entries);
        return entries;
    }

    private static void Flatten(JsonElement element, string? prefix, Dictionary<string, string> entries)
    {
        foreach (var property in element.EnumerateObject())
        {
            var key = prefix is null ? property.Name : $"{prefix}.{property.Name}";

            if (property.Value.ValueKind == JsonValueKind.Object)
                Flatten(property.Value, key, entries);
            else
                entries[key] = property.Value.GetString() ?? string.Empty;
        }
    }
}
