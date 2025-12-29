using System.Globalization;

namespace Pis;

public static class ProductFileLoader
{
    public static IProduct[] LoadAll(string path)
    {
        var list = new List<IProduct>();

        int lineNo = 0;
        foreach (var raw in File.ReadLines(path))
        {
            lineNo++;
            var line = raw.Trim();

            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                continue;

            var parts = line.Split(';');

            if (parts[0] == "Fruit")
            {
                if (parts.Length != 5)
                    throw new FormatException($"Invalid Fruit format at line {lineNo}");

                string type = parts[1];
                string variety = parts[2];
                decimal price = decimal.Parse(parts[3], CultureInfo.InvariantCulture);
                string country = parts[4];

                list.Add(new Fruit(type, variety, price, country));
            }
            else if (parts[0] == "Juice")
            {
                if (parts.Length != 3)
                    throw new FormatException($"Invalid Juice format at line {lineNo}");

                string madeFrom = parts[1];
                decimal price = decimal.Parse(parts[2], CultureInfo.InvariantCulture);

                list.Add(new Juice(price, madeFrom));
            }
            else
            {
                throw new FormatException($"Unknown type at line {lineNo}");
            }
        }

        return list.ToArray();
    }
}
