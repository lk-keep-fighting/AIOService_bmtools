using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Dto.SqlDto
{
    public enum SqlColumnDtoSqlType
    {
        sqlInt=1,
        sqlString=2,
        sqlBool=3,
        sqlDate=4,
    }
    public class SqlColumnDto
    {
        /// <summary>
        /// 数据库列名
        /// </summary>
        /// <value>The name.</value>
        public string Name { get; set; }
        /// <summary>
        /// 数据库字段类型,int
        /// </summary>
        /// <value>The type of the SQL.</value>
        public SqlColumnDtoSqlType SqlType { get; set; }
        /// <summary>
        /// 是否为自增列
        /// </summary>
        /// <value><c>true</c> if this instance is aid; otherwise, <c>false</c>.</value>
        public bool IsAid { get; set; }
    }
}
