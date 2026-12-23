using MyMes.Domain.ExternalMessagesQue;

namespace MyMes.Infrastructure.Repositorys.Interfaces
{
    public interface IExternalMessagesQueRepository
    {
        Task<IEnumerable<ExternalMessagesQueSetting>> GetSettings();
        Task AddSettings(ExternalMessagesQueSetting settings);
        Task CreateMessageQue(ExternalMessagesQue message);

        Task<IEnumerable<ExternalMessagesQue>> GetMessages();
    }
}
