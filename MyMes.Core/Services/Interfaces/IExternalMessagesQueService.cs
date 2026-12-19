using MyMes.Domain.Dtos.ExternalMessagesQue;

namespace MyMes.Core.Services.Interfaces
{
    public interface IExternalMessagesQueService
    {
        Task<IEnumerable<ExternalMessagesQueSettingDto>> GetSettings();
        Task AddSettings(ExternalMessagesQueSettingDto settings);
    }
}
