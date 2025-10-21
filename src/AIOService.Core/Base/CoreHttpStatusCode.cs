using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService
{
    public enum CoreHttpStatusCode
    {
        Error = 600,
        新建失败 = 610,
        新建的数据已存在 = 611,
        删除失败 = 620,
        删除的数据不存在 = 621,
        更新失败 = 630,
        更新的数据不存在 = 631,
        查询失败 = 640,
        查询的数据不存在 = 641,
        校验失败 = 650,
        校验的数据不存在 = 651,
        用户关联多租户 = 700
    }
}
