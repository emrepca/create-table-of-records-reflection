using System.Reflection;

namespace TableOfRecords;

/// <summary>
/// Presents method that write in table form to the text stream a set of elements of type T.
/// </summary>
public static class TableOfRecordsCreator
{
    /// <summary>
    /// Write in table form to the text stream a set of elements of type T (<see cref="ICollection{T}"/>),
    /// where the state of each object of type T is described by public properties that have only build-in
    /// type (int, char, string etc.)
    /// </summary>
    /// <typeparam name="T">Type selector.</typeparam>
    /// <param name="collection">Collection of elements of type T.</param>
    /// <param name="writer">Text stream.</param>
    /// <exception cref="ArgumentNullException">Throw if <paramref name="collection"/> is null.</exception>
    /// <exception cref="ArgumentNullException">Throw if <paramref name="writer"/> is null.</exception>
    /// <exception cref="ArgumentException">Throw if <paramref name="collection"/> is empty.</exception>
    public static void WriteTable<T>(ICollection<T>? collection, TextWriter? writer)
    {
        ArgumentNullException.ThrowIfNull(collection);

        if (collection.Count == 0)
        {
            throw new ArgumentException("Collection cannot be empty.");
        }

        ArgumentNullException.ThrowIfNull(writer);

        PropertyInfo[] properties = typeof(T).GetProperties()
            .Where(p => p.PropertyType.IsPrimitive || p.PropertyType == typeof(string) || p.PropertyType == typeof(DateTime))
            .ToArray();

        if (properties.Length == 0)
        {
            throw new ArgumentException("Type must have at least one public property.");
        }

        Dictionary<PropertyInfo, int> columnWidths = properties.ToDictionary(
            prop => prop,
            prop => Math.Max(prop.Name.Length, collection.Max(item => prop.GetValue(item)?.ToString()?.Length ?? 0)));

        string header = string.Join(" | ", properties.Select(p => p.Name.PadRight(columnWidths[p])));
        writer.WriteLine(header);
        writer.WriteLine(new string('-', header.Length));

        foreach (var item in collection)
        {
            string row = string.Join(" | ", properties.Select(p =>
            {
                object? value = p.GetValue(item);
                string stringValue = value?.ToString() ?? string.Empty;
                return p.PropertyType == typeof(int) || p.PropertyType == typeof(double) || p.PropertyType == typeof(DateTime)
                    ? stringValue.PadLeft(columnWidths[p])
                    : stringValue.PadRight(columnWidths[p]);
            }));
            writer.WriteLine(row);
        }
    }
}
