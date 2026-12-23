using MyMes.Domain.Dtos.ExternalMessagesQue;
using MyMes.Domain.Dtos.Product;

namespace MyMes.Core.Services.Interfaces
{
    public interface IExternalMessagesQueService
    {
        Task<IEnumerable<ExternalMessagesQueSettingDto>> GetSettings();
        Task AddSettings(ExternalMessagesQueSettingDto settings);
        Task CreateProductMessageQue(ProductDto productDto);

        Task<IEnumerable<ExternalMessagesQueDto>> GetMessages();
    }
}
