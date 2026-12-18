namespace MyMes.Domain.Product
{
    public class Product : MesEntity
    {
        public string Sku { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Version Version { get; set; }
        public ItemType ItemType { get; set; } = ItemType.RAW_MATERIAL;
        public string MeasureType { get; set; }
        public ICollection<Bom>? Bom { get; set; }
        public Packaging Packaging { get; set; }
    }
}
