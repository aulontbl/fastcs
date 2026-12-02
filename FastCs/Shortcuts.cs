using System.Globalization;

namespace FastCs;

public static class Shortcuts
{
    // Console
    public static void print(object? value) => Console.WriteLine(value);
    public static void print() => Console.WriteLine();
    public static void write(object? value) => Console.Write(value);
    public static string? read() => Console.ReadLine();
    public static void clear() => Console.Clear();

    // Conversion (culture-invariant for portable results)
    public static int to_i(string value) => int.Parse(value, CultureInfo.InvariantCulture);
    public static long to_l(string value) => long.Parse(value, CultureInfo.InvariantCulture);
    public static double to_d(string value) => double.Parse(value, CultureInfo.InvariantCulture);
    public static float to_f(string value) => float.Parse(value, CultureInfo.InvariantCulture);
    public static bool to_b(string value) => bool.Parse(value);
    public static string txt(object? value) => Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";

    // Strings
    public static int len(string value) => value.Length;
    public static bool empty(string? value) => string.IsNullOrEmpty(value);
    public static bool blank(string? value) => string.IsNullOrWhiteSpace(value);
    public static string upper(string value) => value.ToUpperInvariant();
    public static string lower(string value) => value.ToLowerInvariant();
    public static string trim(string value) => value.Trim();

    // Collections
    public static List<T> list<T>(params T[] values) => new(values);
    public static Dictionary<TKey, TValue> dict<TKey, TValue>() where TKey : notnull => new();
    public static int len<T>(ICollection<T> values) => values.Count;

    // Math and utilities
    public static int rnd(int minInclusive, int maxExclusive) => Random.Shared.Next(minInclusive, maxExclusive);
    public static int abs(int value) => Math.Abs(value);
    public static int min(int a, int b) => Math.Min(a, b);
    public static int max(int a, int b) => Math.Max(a, b);
    public static int clamp(int value, int minValue, int maxValue) => Math.Clamp(value, minValue, maxValue);
    public static DateTime now() => DateTime.Now;
    public static Guid guid() => Guid.NewGuid();
    public static void sleep(int milliseconds) => Thread.Sleep(milliseconds);
}