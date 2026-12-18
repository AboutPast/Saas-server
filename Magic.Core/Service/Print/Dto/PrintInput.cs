using Magic.Core.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Core.Service.Print.Dto;
public class PagePrintInput : PageInputBase
{
    public long Id { get; set; }
    /// <summary>
    /// 名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 编码
    /// </summary>
    public string Code { get; set; }
}

public class AddPrintInput : SysPrint
{
    /// <summary>
    /// 名称
    /// </summary>
    [Required(ErrorMessage = "模板名称不能为空")]
    public override string Name { get; set; }
}

public class UpdatePrintInput : AddPrintInput
{
}

public class DeletePrintInput 
{
    [Required(ErrorMessage = "Id不能为空")]
    public long Id { get; set; }
}
public class QueryPrintInput
{
    public long Id { get; set; }

    /// <summary>
    /// 编码
    /// </summary>
    public string Code { get; set; }
}