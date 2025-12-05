
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2016.Excel;
using TestProject.Interfaces;

namespace TestProject
{
    public class ExcelFileParser : IFileParser
    {
        public async Task<List<Product>> ParseFileAsync(IFormFile fileUpload, CancellationToken cancellationToken)
        {
            List<Product> products = new List<Product>();
            using (var stream = new MemoryStream())
            {
                await fileUpload.CopyToAsync(stream);
                using (var workbook = new XLWorkbook(stream))
                {
                    var worksheet = workbook.Worksheets.First();
                    var rows = worksheet?.RangeUsed()?.RowsUsed();
                    if (rows != null)
                    {
                        // Skip header row
                        foreach (var row in rows!.Skip(1))
                        {
                            var info = new Product
                            {
                                Name = row.Cell(1).GetString(),
                                MeasurementUnit = row.Cell(2).GetString(),
                                PricePerUnit = row.Cell(3).GetValue<decimal>(),
                                Amount = row.Cell(4).GetValue<int>(),
                                Processed = false
                            };
                            products.Add(info); 
                        }
                    }
                    else
                    {
                        throw new Exception("Excel file is empty");
                    }
                }
            }
            return products;
        }
    }
}
