using TestProject.Interfaces;

namespace TestProject
{
    public class FileService
    {
        private readonly FileParserFactory _parserFactory;
        private readonly IAppRepository _repository;

        public FileService(FileParserFactory parserFactory, IAppRepository repository)
        {
            _parserFactory = parserFactory;
            _repository = repository;
        }

        public async Task ProcessFileAsync(IFormFile file, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var parser = _parserFactory.CreateParser(file.FileName);

            using var stream = file.OpenReadStream();

            var products = await parser.ParseFileAsync(file, cancellationToken);

            foreach (var product in products)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await _repository.AddProductAsync(product, cancellationToken);
            }

            await _repository.SaveChangesAsync(cancellationToken);
        }
    }

}
