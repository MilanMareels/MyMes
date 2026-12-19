namespace MyMes.Domain.Dtos.ExternalMessagesQue
{
    public class ExternalMessagesQueSettingDto
    {
        public int Timer { get; set; } = 30000; // 30 Sec
        public int Items { get; set; } = 10;
    }
}
