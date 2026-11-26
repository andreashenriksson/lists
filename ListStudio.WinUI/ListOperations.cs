using System.Globalization;

namespace ListStudio;

internal static class ListOperations
{
    public static int Count(string input) => Tokenize(input).Length;

    public static string FindDuplicates(string input)
    {
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        var duplicates = new List<string>();

        foreach (var value in Tokenize(input))
        {
            if (counts.TryGetValue(value, out var count))
            {
                if (count == 1)
                {
                    duplicates.Add(value);
                }

                counts[value] = count + 1;
            }
            else
            {
                counts.Add(value, 1);
            }
        }

        return string.Join(Environment.NewLine, duplicates);
    }

    public static string FindUniqueValues(string input)
    {
        var values = Tokenize(input);
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);

        foreach (var value in values)
        {
            counts[value] = counts.GetValueOrDefault(value) + 1;
        }

        return string.Join(Environment.NewLine, values.Where(value => counts[value] == 1));
    }

    public static string FormatSql(string input)
    {
        var values = Tokenize(input)
            .SelectMany(value => value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .ToArray();

        if (values.Length == 0)
        {
            return string.Empty;
        }

        var formattedValues = values.Select(value => $"'{value.Replace("'", "''", StringComparison.Ordinal)}'");
        return $"({string.Join(", ", formattedValues)})";
    }

    public static string Search(string input, string query)
    {
        var matches = Tokenize(input).Where(value => value.Contains(query, StringComparison.Ordinal));
        return string.Join(Environment.NewLine, matches);
    }

    public static string Sort(string input, bool descending)
    {
        var values = Tokenize(input);
        var areIntegers = values.All(value =>
            long.TryParse(value, NumberStyles.Integer, CultureInfo.CurrentCulture, out _));

        if (areIntegers)
        {
            var sortedNumbers = descending
                ? values.OrderByDescending(value => long.Parse(value, NumberStyles.Integer, CultureInfo.CurrentCulture))
                : values.OrderBy(value => long.Parse(value, NumberStyles.Integer, CultureInfo.CurrentCulture));
            return string.Join(Environment.NewLine, sortedNumbers);
        }

        var sortedText = descending
            ? values.OrderByDescending(value => value, StringComparer.CurrentCultureIgnoreCase)
            : values.OrderBy(value => value, StringComparer.CurrentCultureIgnoreCase);
        return string.Join(Environment.NewLine, sortedText);
    }

    private static string[] Tokenize(string input) =>
        input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
