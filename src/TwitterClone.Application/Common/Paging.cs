namespace TwitterClone.Application.Common;

/// <summary>A page of items plus an opaque cursor for the next page (null when there is none).</summary>
public sealed record CursorPage<T>(IReadOnlyList<T> Items, string? NextCursor);

/// <summary>Keyset paging on creation time: the cursor is the CreatedAt ticks of the last item.</summary>
public static class Cursor
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 50;

    public static DateTime? Decode(string? cursor) =>
        long.TryParse(cursor, out var ticks) && ticks > 0 ? new DateTime(ticks, DateTimeKind.Utc) : null;

    public static string Encode(DateTime createdAt) => createdAt.Ticks.ToString();

    public static int ClampPageSize(int? size) => Math.Clamp(size ?? DefaultPageSize, 1, MaxPageSize);
}
