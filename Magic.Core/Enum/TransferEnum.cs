using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Enum;

public enum TransferEnum
{
    [Description("否")]
    否 = 0,
    [Description("是")]
    是 = 1,
    [Description("仅科二")]
    仅科二 =3,
    [Description("仅科三")]
    仅科三 = 4

}
