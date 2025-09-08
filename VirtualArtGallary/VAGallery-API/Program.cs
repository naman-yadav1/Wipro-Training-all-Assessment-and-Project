using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using VirtualArtGalleryAPI.Data;
using VAGallery_API.Services;
using VAGallery_API.MainApp;  // Namespace where MainModule resides

class Program
{
    static async Task Main(string[] args)
    {
        // Create Host with DI scope and configuration like WebApplication but for console
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                // Register DbContext with SQL Server using connection string
                services.AddDbContext<VirtualArtGalleryContext>(options =>
                    options.UseSqlServer(
                        context.Configuration.GetConnectionString("VirtualArtGalleryConnection")));

                // Register your service interface and implementation
                services.AddScoped<IVirtualArtGalleryService, VirtualArtGalleryService>();

                // Register MainModule itself if needed for DI
                services.AddScoped<MainModule>();
            })
            .Build();

        // Resolve MainModule from DI and run the menu asynchronously
        var mainModule = host.Services.GetRequiredService<MainModule>();
        await mainModule.RunAsync();
    }
}
