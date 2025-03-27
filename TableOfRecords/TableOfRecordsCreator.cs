using System.Reflection;
using System.Text;

namespace TableOfRecords
{
    public static class TableOfRecordsCreator
    {
        public static void WriteTable<T>(ICollection<T> collection, TextWriter writer)
        {
            if (collection == null)
            {
                throw new ArgumentNullException(nameof(collection), "Collection cannot be null.");
            }

            if (collection.Count == 0)
            {
                throw new ArgumentException("Collection cannot be empty.", nameof(collection));
            }

            if (writer == null)
            {
                throw new ArgumentNullException(nameof(writer), "TextWriter cannot be null.");
            }

            PropertyInfo[] properties = typeof(T).GetProperties();

            int[] columnWidths = CalculateColumnWidths(collection, properties);

            WriteHeader(writer, properties, columnWidths);

            WriteRows(writer, collection, properties, columnWidths);
        }

        private static int[] CalculateColumnWidths<T>(ICollection<T> collection, PropertyInfo[] properties)
        {
            int[] columnWidths = new int[properties.Length];

            for (int i = 0; i < properties.Length; i++)
            {
                int maxWidth = properties[i].Name.Length;

                foreach (var item in collection)
                {
                    var value = properties[i].GetValue(item);
                    if (value != null)
                    {
                        var length = value.ToString().Length;
                        var valueLength = length;
                        maxWidth = Math.Max(maxWidth, valueLength);
                    }
                }

                columnWidths[i] = maxWidth;
            }

            return columnWidths;
        }

        private static void WriteHeader(TextWriter writer, PropertyInfo[] properties, int[] columnWidths)
        {
            writer.WriteLine(GetSeparatorLine(columnWidths));

            writer.Write("|");
            for (int i = 0; i < properties.Length; i++)
            {
                writer.Write($" {properties[i].Name.PadRight(columnWidths[i])} |");
            }

            writer.WriteLine();

            writer.WriteLine(GetSeparatorLine(columnWidths));
        }

        private static void WriteRows<T>(TextWriter writer, ICollection<T> collection, PropertyInfo[] properties, int[] columnWidths)
        {
            foreach (var item in collection)
            {
                writer.Write("|");
                for (int i = 0; i < properties.Length; i++)
                {
                    var value = properties[i].GetValue(item);
                    string formattedValue = value?.ToString() ?? string.Empty;

                    if (properties[i].PropertyType == typeof(int) || properties[i].PropertyType == typeof(byte) || properties[i].PropertyType == typeof(short) || properties[i].PropertyType == typeof(long) || properties[i].PropertyType == typeof(decimal) || properties[i].PropertyType == typeof(double) || properties[i].PropertyType == typeof(float))
                    {
                        writer.Write($" {formattedValue.PadLeft(columnWidths[i])} |");
                    }
                    else
                    {
                        writer.Write($" {formattedValue.PadRight(columnWidths[i])} |");
                    }
                }

                writer.WriteLine();
                writer.WriteLine(GetSeparatorLine(columnWidths));
            }
        }

        private static string GetSeparatorLine(int[] columnWidths)
        {
            StringBuilder lineBuilder = new StringBuilder("+");
            foreach (int width in columnWidths)
            {
                _ = lineBuilder.Append(new string('-', width + 2)).Append('+');
            }

            return lineBuilder.ToString();
        }
    }
}
