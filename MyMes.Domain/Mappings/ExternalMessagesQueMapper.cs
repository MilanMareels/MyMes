using MyMes.Domain.Dtos.ExternalMessagesQue;
using Riok.Mapperly.Abstractions;
using ExternalMessagesQueSetting = MyMes.Domain.ExternalMessagesQue.ExternalMessagesQueSetting;

namespace MyMes.Domain.Mappings
{
    [Mapper]
    public partial class ExternalMessagesQueMapper
    {
        public partial IEnumerable<ExternalMessagesQueSettingDto> ToDtos(IEnumerable<ExternalMessagesQueSetting> query);

        public partial ExternalMessagesQueSettingDto ToDto(ExternalMessagesQueSetting setting);
        public partial ExternalMessagesQueSetting ToEntity(ExternalMessagesQueSettingDto setting);

        public partial ExternalMessagesQueDto ToQueDto(ExternalMessagesQue.ExternalMessagesQue setting);
        public partial ExternalMessagesQue.ExternalMessagesQue ToQueEntity(ExternalMessagesQueDto setting);
        public partial IEnumerable<ExternalMessagesQueDto> ToExternalMessagesQueDtos(IEnumerable<ExternalMessagesQue.ExternalMessagesQue> query);
    }
}
