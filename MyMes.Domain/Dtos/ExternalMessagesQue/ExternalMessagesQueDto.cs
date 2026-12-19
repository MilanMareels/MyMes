using MyMes.Domain.ExternalMessagesQue;

namespace MyMes.Domain.Dtos.ExternalMessagesQue
{
    public class ExternalMessagesQueDto
    {
        public string JSON { get; set; }
        public string Name { get; set; }
        public ExternalMessagesQueStatuses ExternalMessagesQueStatus { get; set; } = ExternalMessagesQueStatuses.NEW;
        public bool IsProcessed { get; set; } = false;
        public bool IsError { get; set; } = false;
    }
}
