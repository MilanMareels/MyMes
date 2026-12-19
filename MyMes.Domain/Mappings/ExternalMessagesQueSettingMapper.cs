using MyMes.Domain.Dtos.ExternalMessagesQue;
using MyMes.Domain.ExternalMessagesQue;
using Riok.Mapperly.Abstractions;

namespace MyMes.Domain.Mappings
{
    [Mapper]
    public partial class ExternalMessagesQueSettingMapper
    {
        public partial IEnumerable<ExternalMessagesQueSettingDto> ToDtos(IEnumerable<ExternalMessagesQueSetting> query);

        public partial ExternalMessagesQueSettingDto ToDto(ExternalMessagesQueSetting setting);
        public partial ExternalMessagesQueSetting ToEntity(ExternalMessagesQueSettingDto setting);
    }
}
