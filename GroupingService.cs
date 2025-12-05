using DocumentFormat.OpenXml.Drawing.Charts;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TestProject.Interfaces;

namespace TestProject
{
    public class GroupingService
    {
        private readonly InfoContext _infoContext;
        private readonly IAppRepository _appRepository;

        public GroupingService(InfoContext infoContext, IAppRepository appRepository)
        {
            _infoContext = infoContext;
            _appRepository = appRepository;
        }

        public async Task GroupProducts(CancellationToken cancellationToken)
        {            
            var all = await _appRepository.GetProductsAsync(cancellationToken);
            var allProducts = all.Where(p => !p.Processed).ToList();
            if (!allProducts.Any())
                return;

            var unitItems = new List<(Product product, decimal price)>();
            foreach (var product in allProducts)
            {
                for (int i = 0; i < product.Amount; i++)
                    unitItems.Add((product, product.PricePerUnit));
            }

            var sortedItems = unitItems.OrderByDescending(x => x.price).ToList();

            var groupsToAdd = new List<Models>();
            var detailedGroupsToAdd = new List<DetailedGroup>();
            var groupTotals = new List<decimal>();

            foreach (var item in sortedItems)
            {
                bool placed = false;

                for (int i = 0; i < groupsToAdd.Count; i++)
                {
                    if (groupTotals[i] + item.price <= 200)
                    {
                        var existing = detailedGroupsToAdd
                            .FirstOrDefault(d => d.GroupIndex == i && d.ProductId == item.product.Id);

                        if (existing != null)
                            existing.Amount++;
                        else
                            detailedGroupsToAdd.Add(new DetailedGroup
                            {
                                GroupIndex = i,
                                ProductId = item.product.Id,
                                Name = item.product.Name,
                                MeasurementUnit = item.product.MeasurementUnit,
                                Amount = 1,
                                PricePerUnit = item.product.PricePerUnit
                            });

                        groupTotals[i] += item.price;
                        placed = true;
                        break;
                    }
                }

                if (!placed)
                {
                    // Create new group
                    groupsToAdd.Add(new Models { Name = "" });
                    groupTotals.Add(item.price);

                    detailedGroupsToAdd.Add(new DetailedGroup
                    {
                        GroupIndex = groupsToAdd.Count - 1,
                        ProductId = item.product.Id,
                        Name = item.product.Name,
                        MeasurementUnit = item.product.MeasurementUnit,
                        Amount = 1,
                        PricePerUnit = item.product.PricePerUnit
                    });
                }
            }
            // Calculate TotalAmount and temporary names
            for (int i = 0; i < groupsToAdd.Count; i++)
            {
                groupsToAdd[i].TotalAmount = detailedGroupsToAdd
                    .Where(d => d.GroupIndex == i)
                    .Sum(d => d.PricePerUnit * d.Amount);

                groupsToAdd[i].Name = $"Группа {i + 1}";
            }
            using var transaction = await _infoContext.Database.BeginTransactionAsync();
            try
            {
                

                // Save groups
                await _appRepository.AddGroupsAsync(groupsToAdd, cancellationToken);
                await _appRepository.SaveChangesAsync(cancellationToken);

                // Assign real GroupId to detailed groups
                foreach (var d in detailedGroupsToAdd)
                {
                    d.GroupId = groupsToAdd[d.GroupIndex].Id;
                    d.GroupIndex = 0; // clear temporary index
                }

                // Save detailed groups
                await _appRepository.AddDetailedGroupsAsync(detailedGroupsToAdd, cancellationToken);
                await _appRepository.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            foreach (var product in allProducts)
                product.Processed = true;

            await _appRepository.SaveChangesAsync(cancellationToken);
        }
    }
}
