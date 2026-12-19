using MyMes.Core.Services.Interfaces;
using MyMes.Domain.Dtos.ExternalMessagesQue;
using MyMes.Domain.Mappings;
using MyMes.Infrastructure.Repositorys.Interfaces;

namespace MyMes.Core.Services
{
    public class ExternalMessagesQueService(IExternalMessagesQueRepository _repo, ExternalMessagesQueSettingMapper _mapper) : IExternalMessagesQueService
    {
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
    }
}
