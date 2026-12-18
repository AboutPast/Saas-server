using System.Collections.Generic;
using System.Linq;

namespace Magic.Core;

public class PageResult<T>
{
    public int PageNo { get; set; }
    public int PageSize { get; set; }
    public int TotalPage { get; set; }
    public int TotalRows { get; set; }
    public List<T> Rows { get; set; }
}

/// <summary>
/// 小诺分页列表结果
/// </summary>
public static class PageResult
{
    /// <summary>
    /// 替换sqlsugar分页
    /// </summary>
    /// <param name="page"></param>
    /// <returns></returns>
    public static PageResult<T> XnPagedResult<T>(this SqlSugarPagedList<T> page)
    {
        return new PageResult<T>
        {
            PageNo = page.PageIndex,
            PageSize = page.PageSize,
            TotalPage = page.TotalPages,
            TotalRows = page.TotalCount,
            Rows = page.Items.ToList()
        };
    }
}
