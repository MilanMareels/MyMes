using System.Text.Json;
using MyMes.Domain.Dtos.Product;
using MyMes.Domain.ExternalMessagesQue;
using MyMes.Domain.Mappings;
using MyMes.Infrastructure.Context;

namespace MyMes.BackgroundServices.Mappers.Product;

public static class ProductMessageMapper
{
    public static async Task<string> Map(ExternalMessagesQue item, MyMesContext context, ProductMapper productMapper)
    {
        var newProduct = productMapper.ToEntity(JsonSerializer.Deserialize<ProductDto>(item.JSON));
        item.ExternalMessagesQueStatus = ExternalMessagesQueStatuses.PROCESSED;
        item.IsProcessed = true;
        await context.Products.AddAsync(newProduct);

        await context.SaveChangesAsync();

        return newProduct.Sku;
    }
}
