using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System.Threading;
using System.Threading.Tasks;

namespace TestProject
{
    public class GroupProductsTaskManager : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public GroupProductsTaskManager(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            // Run repeatedly until app shuts down
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var groupingService = scope.ServiceProvider.GetRequiredService<GroupingService>();
                        await groupingService.GroupProducts(cancellationToken);
                    }
                }
                catch (Exception ex)
                {
                    // Log exception (replace with your logger)
                    Console.WriteLine($"Error running GroupProducts: {ex.Message}");
                }

                // Wait for 5 minutes
                await Task.Delay(TimeSpan.FromMinutes(5), cancellationToken);
            }
        }
    }

}
