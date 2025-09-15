using Microsoft.EntityFrameworkCore;
using OrderProcessing.Core.Data;
using OrderProcessing.Worker;

var builder = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        var configuration = context.Configuration;
        var connectionString = configuration.GetValue<string>("ConnectionStrings:DefaultConnection")
            ?? "Server=sqlserver;Database=orders;User Id=sa;Password=Your_password123;TrustServerCertificate=True;";

        services.AddDbContext<OrdersDbContext>(options => options.UseSqlServer(connectionString));
        services.AddHostedService<OrdersProcessingWorker>();
    })
    .ConfigureLogging(logging => logging.AddConsole());

await builder.RunConsoleAsync();
