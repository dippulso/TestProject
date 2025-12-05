namespace TestProject.Interfaces
{
    public interface IFileParser
    {
        public Task<List<Product>> ParseFileAsync(IFormFile file, CancellationToken cancellationToken);
    }
}
