using MyMes.Core.Services.Interfaces;
using MyMes.Domain.Dtos.ExternalMessagesQue;
using MyMes.Domain.Dtos.Product;
using MyMes.Domain.ExternalMessagesQue;
using MyMes.Domain.Mappings;
using MyMes.Infrastructure.Repositorys.Interfaces;
using System.Text.Json;

namespace MyMes.Core.Services
{
    public class ExternalMessagesQueService(IExternalMessagesQueRepository _repo, ExternalMessagesQueMapper _mapper) : IExternalMessagesQueService
    {
        public const string ProductMessageName = "product";
        public async Task AddSettings(ExternalMessagesQueSettingDto settings)
        {
            var newSettings = _mapper.ToEntity(settings);
            await _repo.AddSettings(newSettings);
        }

        public async Task<IEnumerable<ExternalMessagesQueSettingDto>> GetSettings()
        {
            var settings = await _repo.GetSettings();
            return _mapper.ToDtos(settings);
        }

        public async Task CreateProductMessageQue(ProductDto productDto)
        {
            ExternalMessagesQueDto newMessage = new ExternalMessagesQueDto
            {
                JSON = JsonSerializer.Serialize<ProductDto>(productDto),
                Name = ProductMessageName,
            };
            var message = _mapper.ToQueEntity(newMessage);
            await _repo.CreateMessageQue(message);
        }

        public async Task<IEnumerable<ExternalMessagesQueDto>> GetMessages()
        {
            var messages = await _repo.GetMessages();
            return _mapper.ToExternalMessagesQueDtos(messages);
        }
    }
}
