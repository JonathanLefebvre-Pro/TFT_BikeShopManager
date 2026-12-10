// Read/write helpers for localStorage. Storage can be unavailable (private mode, quota...) :
// reading then returns the default value and writing is silently ignored.

export function readStoredBoolean(key: string, defaultValue: boolean): boolean {
  try {
    const value = localStorage.getItem(key);
    return value === null ? defaultValue : value === 'true';
  } catch {
    return defaultValue;
  }
}

export function writeStoredBoolean(key: string, value: boolean) {
  try {
    localStorage.setItem(key, String(value));
  } catch {
    // Storage unavailable : the value only lasts for the session.
  }
}
