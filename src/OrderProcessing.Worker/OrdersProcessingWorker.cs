using Microsoft.EntityFrameworkCore;
using OrderProcessing.Core.Data;
using OrderProcessing.Core.Models;
using System.Threading.Channels;

namespace OrderProcessing.Worker;

public class OrdersProcessingWorker : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<OrdersProcessingWorker> _logger;
    private readonly Channel<Guid> _channel;
    private readonly int _maxConcurrency = 8;

    public OrdersProcessingWorker(IServiceProvider services, ILogger<OrdersProcessingWorker> logger)
    {
        _services = services;
        _logger = logger;
        // Channel to coordinate order IDs to process
        _channel = Channel.CreateUnbounded<Guid>();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Worker starting.");

        // Start background loop that enqueues new pending orders periodically
        var enqueueTask = Task.Run(() => EnqueuePendingOrdersLoop(stoppingToken), stoppingToken);

        // Start consumer tasks to process orders with limited concurrency
        var semaphore = new SemaphoreSlim(_maxConcurrency);
        var consumers = Enumerable.Range(0, _maxConcurrency).Select(_ => Task.Run(async () =>
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var orderId = await _channel.Reader.ReadAsync(stoppingToken);
                await semaphore.WaitAsync(stoppingToken);
                _ = ProcessOrder(orderId, stoppingToken).ContinueWith(t => semaphore.Release());
            }
        }, stoppingToken)).ToArray();

        await Task.WhenAll(consumers.Concat(new[] { enqueueTask }));
    }

    private async Task EnqueuePendingOrdersLoop(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();

                var pending = await db.Orders
                    .Where(o => o.Status == OrderStatus.Pending)
                    .OrderBy(o => o.CreatedAt)
                    .Take(100)
                    .Select(o => o.Id)
                    .ToListAsync(stoppingToken);

                foreach (var id in pending)
                {
                    await _channel.Writer.WriteAsync(id, stoppingToken);
                    _logger.LogInformation("Enqueued order {OrderId} for processing.", id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while enqueueing pending orders.");
            }

            // Poll interval
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }

    private async Task ProcessOrder(Guid orderId, CancellationToken ct)
    {
        try
        {
            using var scope = _services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
            var order = await db.Orders.FirstOrDefaultAsync(o => o.Id == orderId, ct);
            if (order == null) return;

            order.Status = OrderStatus.Validating;
            await db.SaveChangesAsync(ct);

            // Parallel validations example: inventory check, payment verification, fraud check
            var validations = new List<Func<CancellationToken, Task<(bool ok, string? reason)>>>()
            {
                async (token) => { await Task.Delay(300, token); return (true, null); }, // inventory
                async (token) => { await Task.Delay(250, token); return (true, null); }, // payment
                async (token) => { await Task.Delay(200, token); return (true, null); }  // fraud
            };

            // Run validations in parallel and gather results
            var validationTasks = validations.Select(v => v(ct)).ToArray();
            var results = await Task.WhenAll(validationTasks);

            if (results.All(r => r.ok))
            {
                order.Status = OrderStatus.Processed;
                order.FailureReason = null;
                _logger.LogInformation("Order {OrderId} processed successfully.", orderId);
            }
            else
            {
                order.Status = OrderStatus.Failed;
                order.FailureReason = string.Join("; ", results.Where(r => !r.ok).Select(r => r.reason));
                _logger.LogWarning("Order {OrderId} failed validations: {Reason}", orderId, order.FailureReason);
            }

            await db.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Processing failed for order {OrderId}", orderId);
            using var scope = _services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
            var order = await db.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
            if (order != null)
            {
                order.Status = OrderStatus.Failed;
                order.FailureReason = ex.Message;
                await db.SaveChangesAsync();
            }
        }
    }
}
