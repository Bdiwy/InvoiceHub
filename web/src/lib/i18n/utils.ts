export type Locale = 'en' | 'ar'

export const LOCALE_STORAGE_KEY = 'portal-panel-locale'

export function getNestedString(obj: unknown, key: string): string | undefined {
  const parts = key.split('.')
  let cur: unknown = obj
  for (const part of parts) {
    if (cur == null || typeof cur !== 'object') return undefined
    cur = (cur as Record<string, unknown>)[part]
  }
  return typeof cur === 'string' ? cur : undefined
}
