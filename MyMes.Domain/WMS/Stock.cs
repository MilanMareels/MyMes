namespace MyMes.Domain.WMS
{
    public class Stock : MesEntity
    {
        public string Name { get; set; }
        public string Location { get; set; }
        public ICollection<Container>? Containers { get; set; }
    }
}
