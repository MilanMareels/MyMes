using Microsoft.EntityFrameworkCore;
using MyMes.BackgroundServices.Helpers;
using MyMes.BackgroundServices.Mappers.Product;
using MyMes.Domain.Dtos.Product;
using MyMes.Domain.ExternalMessagesQue;
using MyMes.Domain.Mappings;
using MyMes.Infrastructure.Context;
using System.Text.Json;

namespace MyMes.BackgroundServices.Services
{
    public class ExternalMessagesQueService(ILogger<ExternalMessagesQueService> _logger, IServiceScopeFactory _scopeFactory) : BackgroundService
    {
        public const string LogColorRed = "\u001b[31m";
        public const string LogColorGreen = "\u001b[32m";
        public const string LogColorYelow = "\u001b[33m";
        public const string LogColorBlue = "\u001b[34m";

        public const string ProductMessageName = "product";

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<MyMesContext>();
                    var productMapper = scope.ServiceProvider.GetRequiredService<ProductMapper>();

                    var externalMessagesQueSetting = await context.ExternalMessagesQueSettings.FirstOrDefaultAsync();
                    var externalMessagesQues = await context.ExternalMessagesQues.Where(x => !x.IsError && !x.IsProcessed).Take(externalMessagesQueSetting.Items).ToListAsync();
                    var externalMessagesQueCount = externalMessagesQues.Count;

                    if (externalMessagesQues.Count > 0)
                    {
                        _logger.LogInformation("{Color}External Messages Que Service is running at: {Time}", LogColorBlue, DateTimeOffset.Now);
                        Console.ResetColor();
                        foreach (var item in externalMessagesQues)
                        {
                            switch (item.Name)
                            {
                                case ProductMessageName:
                                    string sku = await ProductMessageMapper.Map(item, context, productMapper);
                                    _logger.LogInformation("{Color}Product: {sku} added from MessageQue to Product table at: {Time}", LogColorGreen, sku, DateTimeOffset.Now);
                                    Console.ResetColor();
                                    break;
                                default:
                                    break;
                            }
                        }
                        await context.SaveChangesAsync();

                        _logger.LogInformation("{Color}External Messages Que Service processed {itemCount} items at: {Time}", LogColorBlue, externalMessagesQueCount, DateTimeOffset.Now);
                        Console.ResetColor();
                    }
                    else
                    {
                        _logger.LogInformation("{Color}No items to procces: {Time}", LogColorRed, DateTimeOffset.Now);
                        Console.ResetColor();
                    }

                    await Task.Delay(externalMessagesQueSetting.Timer, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in ExternalMessagesQueService");
                    await Task.Delay(30000, stoppingToken);
                }
            }
        }
    }
}
