import { RelativeTimePipe } from './relative-time.pipe';

describe('RelativeTimePipe', () => {
  const pipe = new RelativeTimePipe();
  const now = new Date('2026-06-01T12:00:00Z');
  const ago = (s: number) => new Date(now.getTime() - s * 1000).toISOString();

  it('formats recent times compactly', () => {
    expect(pipe.transform(ago(10), now)).toBe('now');
    expect(pipe.transform(ago(5 * 60), now)).toBe('5m');
    expect(pipe.transform(ago(3 * 3600), now)).toBe('3h');
    expect(pipe.transform(ago(2 * 86400), now)).toBe('2d');
  });
});
