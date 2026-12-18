namespace MyMes.Domain.ExternalMessagesQue
{
    public class ExternalMessagesQue : MesEntity
    {
        public string JSON { get; set; }
        public string Name { get; set; }
        public ExternalMessagesQueStatuses ExternalMessagesQueStatus { get; set; } = ExternalMessagesQueStatuses.NEW;
        public bool IsProcessed { get; set; } = false;
        public bool IsError { get; set; } = false;
    }
}
