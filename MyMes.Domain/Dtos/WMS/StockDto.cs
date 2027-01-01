namespace MyMes.Domain.Dtos.WMS
{
    public class StockDto
    {
        public string Name { get; set; }
        public string Location { get; set; }
        public ICollection<ContainerDto>? Containers { get; set; }
    }
}
