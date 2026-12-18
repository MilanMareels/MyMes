namespace MyMes.Domain.ExternalMessagesQue
{
    public class ExternalMessagesQueSetting : MesEntity
    {
        public int Timer { get; set; } = 30000; // 30 Sec
        public int Items { get; set; } = 10;
    }
}
