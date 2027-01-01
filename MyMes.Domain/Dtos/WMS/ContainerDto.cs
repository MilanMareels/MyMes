namespace MyMes.Domain.Dtos.WMS
{
    public class ContainerDto
    {
        public bool IsBlocked { get; set; } = false;
        public IEnumerable<LotDto>? Lots { get; set; }
    }
}
