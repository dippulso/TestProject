using System.Threading;

namespace TestProject.Interfaces
{
    public interface IAppRepository
    {
        public Task AddProductAsync(Product product, CancellationToken cancellationToken);
        public Task AddGroupsAsync(List<Models> groups, CancellationToken cancellationToken);
        public Task AddDetailedGroupsAsync(List<DetailedGroup> detailedGroups, CancellationToken cancellationToken);
        public Task<List<Product>> GetProductsAsync(CancellationToken cancellationToken);
        public Task SaveChangesAsync(CancellationToken cancellationToken);
        public Task<List<Models>> GetGroupsAsync(CancellationToken cancellationToken);
        public Task<List<DetailedGroup>> GetProductsByGroupAsync(int groupId, CancellationToken cancellationToken);
    }
}
