import { readStoredBoolean, writeStoredBoolean } from './local-storage-utility';

const KEY = 'test.storedBoolean';

describe('local-storage-utility', () => {
  afterEach(() => {
    localStorage.removeItem(KEY);
    vi.restoreAllMocks();
  });

  it('returns the default value when the key is missing', () => {
    expect(readStoredBoolean(KEY, true)).toBe(true);
    expect(readStoredBoolean(KEY, false)).toBe(false);
  });

  it('reads back the written value', () => {
    writeStoredBoolean(KEY, false);
    expect(readStoredBoolean(KEY, true)).toBe(false);
    writeStoredBoolean(KEY, true);
    expect(readStoredBoolean(KEY, false)).toBe(true);
  });

  it('returns the default value when storage is unavailable', () => {
    vi.spyOn(Storage.prototype, 'getItem').mockImplementation(() => {
      throw new Error('unavailable');
    });
    expect(readStoredBoolean(KEY, true)).toBe(true);
  });

  it('ignores write errors when storage is unavailable', () => {
    vi.spyOn(Storage.prototype, 'setItem').mockImplementation(() => {
      throw new Error('unavailable');
    });
    expect(() => writeStoredBoolean(KEY, true)).not.toThrow();
  });
});
