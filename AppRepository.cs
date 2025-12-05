
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using System;
using TestProject.Interfaces;

namespace TestProject
{
    public class AppRepository : IAppRepository
    {
        private readonly InfoContext _context;

        public AppRepository(InfoContext context)
        {
            _context = context;
        }

        public async Task AddDetailedGroupsAsync(List<DetailedGroup> detailedGroups, CancellationToken cancellationToken)
        {
            await _context.DetailedGroups.AddRangeAsync(detailedGroups, cancellationToken);
        }

        public async Task AddGroupsAsync(List<Models> groups, CancellationToken cancellationToken)
        {
            await _context.Groups.AddRangeAsync(groups, cancellationToken);
        }

        public async Task AddProductAsync(Product product, CancellationToken cancellationToken)
        {
            await _context.Products.AddAsync(product, cancellationToken);
        }

        public async Task<List<Models>> GetGroupsAsync(CancellationToken cancellationToken)
        {
            return await _context.Groups.ToListAsync(cancellationToken);
        }

        public async Task<List<Product>> GetProductsAsync(CancellationToken cancellationToken)
        {
            return await _context.Products.ToListAsync(cancellationToken);
        }

        public async Task<List<DetailedGroup>> GetProductsByGroupAsync(int groupId, CancellationToken cancellationToken)
        {
            return await _context.DetailedGroups.Where(x => x.GroupId == groupId).ToListAsync(cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
