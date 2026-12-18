namespace MyMes.Domain.Dtos.Product
{
    public class VersionDto
    {
        public bool Active { get; set; } = false;
        public string Revision { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime EffectiveTo { get; set; }
    }
}
