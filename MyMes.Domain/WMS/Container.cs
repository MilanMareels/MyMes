namespace MyMes.Domain.WMS
{
    public class Container : MesEntity
    {
        public bool IsBlocked { get; set; } = false;
        public IEnumerable<Lot>? Lots { get; set; }
    }
}
