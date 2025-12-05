using TestProject.Interfaces;

namespace TestProject
{
    public class FileParserFactory
    {
        private readonly IServiceProvider _provider;

        public FileParserFactory(IServiceProvider provider)
        {
            _provider = provider;
        }

        public IFileParser CreateParser(string fileName)
        {
            var ext = Path.GetExtension(fileName).ToLower();

            return ext switch
            {
                ".xlsx" => _provider.GetRequiredService<ExcelFileParser>(),
                ".xls" => _provider.GetRequiredService<ExcelFileParser>(),
                _ => throw new NotSupportedException($"Unsupported file type: {ext}"),
            };
        }
    }

}
