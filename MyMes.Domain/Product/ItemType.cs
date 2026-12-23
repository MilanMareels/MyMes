using System.ComponentModel;
using System.Text.Json.Serialization;

namespace MyMes.Domain.Product
{
    public enum ItemType
    {
        [JsonStringEnumMemberName("Raw Material")]
        RAW_MATERIAL,
        [JsonStringEnumMemberName("Intermediate")]
        INTERMEDIATE,
        [JsonStringEnumMemberName("Sales Unit")]
        SALES_UNIT
    }
}
