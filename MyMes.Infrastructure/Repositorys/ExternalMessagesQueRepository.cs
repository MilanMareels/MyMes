using MyMes.Domain.ExternalMessagesQue;
using MyMes.Infrastructure.Context;
using MyMes.Infrastructure.Repositorys.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MyMes.Infrastructure.Repositorys
{
    public class ExternalMessagesQueRepository(MyMesContext _context) : IExternalMessagesQueRepository
    {
        public async Task AddSettings(ExternalMessagesQueSetting settings)
        {
            await _context.AddAsync(settings);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ExternalMessagesQueSetting>> GetSettings()
        {
            return await _context.ExternalMessagesQueSettings.ToListAsync();
        }

        public async Task CreateMessageQue(ExternalMessagesQue message)
        {
            await _context.ExternalMessagesQues.AddAsync(message);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ExternalMessagesQue>> GetMessages()
        {
            return await _context.ExternalMessagesQues.ToListAsync();
        }
    }
}
