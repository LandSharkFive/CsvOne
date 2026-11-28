using System.Globalization;
using System.Text;

namespace CsvOne
{
    public class ItemStore
    {
        /// <summary>
        /// Loads items from a UTF-8 CSV file at the specified path, skipping blank lines.
        /// </summary>
        public static List<Item> Load(string path)
        {
            if (!File.Exists(path)) 
                return new List<Item>();

            var result = new List<Item>();
            using var reader = new StreamReader(path, Encoding.UTF8);

            string? headerLine = reader.ReadLine();
            if (headerLine is null)
            {
                return result;
            }

            string? line;
            int lineNumber = 1;
            while ((line = reader.ReadLine()) is not null)
            {
                lineNumber++;
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                List<string> fields = ParseLine(line);
                if (fields.Count != 4)
                {
                    throw new FormatException($"Line {lineNumber}: Expected 4 columns.");
                }

                try
                {
                    int id = int.Parse(fields[0], CultureInfo.InvariantCulture);
                    string name = Clean(fields[1]);
                    int quantity = int.Parse(fields[2], CultureInfo.InvariantCulture);
                    decimal price = decimal.Parse(fields[3], CultureInfo.InvariantCulture);
                    result.Add(new Item(id, name, quantity, price));
                }
                catch (Exception ex)
                {
                    throw new Exception($"Line {lineNumber}: {ex.Message}", ex);
                }
            }

            return result;
        }

        /// <summary>
        /// Writes all items to a temporary UTF-8 (no BOM) CSV file with a header row.
        /// </summary>
        public static void Save(string path, IEnumerable<Item> rows)
        {
            string tempPath = path + ".tmp";
            var utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

            using (var writer = new StreamWriter(tempPath, append: false, utf8NoBom))
            {
                writer.WriteLine("Id,Name,Quantity,Price");

                foreach (Item row in rows)
                {
                    writer.WriteLine(FormatItem(row));
                }
            }

            File.Move(tempPath, path, overwrite: true);
        }

        // Splits a single CSV line on commas into a list of raw field strings.
        private static List<string> ParseLine(string line)
        {
            return line.Split(',').ToList();
        }

        // Returns true for characters that break CSV formatting.
        private static bool IsBlockedChar(char c) => c is '"' or ',' or '\t' or '\r' or '\n';

        // Removes blocked CSV characters from a string
        private static string Clean(string? value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;

            var sb = new StringBuilder(value.Length);
            foreach (char c in value)
                if (!IsBlockedChar(c)) sb.Append(c);

            return sb.ToString();
        }

        private static string FormatItem(Item item) =>
        string.Join(',',
            item.Id.ToString(CultureInfo.InvariantCulture),
            Clean(item.Name),
            item.Quantity.ToString(CultureInfo.InvariantCulture),
            item.Price.ToString(CultureInfo.InvariantCulture));

    }
}
