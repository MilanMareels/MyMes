namespace MyMes.Domain.Product
{
    public class Packaging : MesEntity
    {
        public string PackageType { get; set; }
        public int InitsPerPackage { get; set; }
        public decimal GrossWeightKg { get; set; }
    }
}
