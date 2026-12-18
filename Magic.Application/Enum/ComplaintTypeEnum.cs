using System.ComponentModel;

namespace Magic.Application.Enum
{
    public enum ComplaintTypeEnum
    {
        [Description("投诉")]
        Complaint = 1,
        [Description("建议")]
        Suggestion = 2,
        [Description("表扬")]
        Praise = 3,
        [Description("咨询")]
        Consultation = 4
    }
}