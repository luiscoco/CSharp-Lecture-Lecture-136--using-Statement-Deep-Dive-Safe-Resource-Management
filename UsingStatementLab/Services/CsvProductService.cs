using System.Globalization;
using UsingStatementLab.Models;

namespace UsingStatementLab.Services;

public static class CsvProductService
{
    public static void ExportProductsToCsv(string filePath, IReadOnlyList<Product> products)
    {
        // This method creates the StreamWriter, so it owns and disposes it.
        using var writer = new StreamWriter(filePath);

        writer.WriteLine("Id,Name,Category,Price");

        foreach (var product in products)
        {
            writer.WriteLine(
                string.Join(
                    ',',
                    product.Id.ToString(CultureInfo.InvariantCulture),
                    product.Name,
                    product.Category,
                    product.Price.ToString(CultureInfo.InvariantCulture)));
        }
    }

    public static List<Product> ImportProductsFromCsv(string filePath)
    {
        // This teaching parser intentionally supports simple comma-separated rows only.
        using var reader = new StreamReader(filePath);
        var products = new List<Product>();

        _ = reader.ReadLine();

        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var columns = line.Split(',');

            products.Add(new Product(
                int.Parse(columns[0], CultureInfo.InvariantCulture),
                columns[1],
                columns[2],
                decimal.Parse(columns[3], CultureInfo.InvariantCulture)));
        }

        return products;
    }
}
