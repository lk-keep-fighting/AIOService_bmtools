using System.Collections.Generic;
namespace AIOService
{
    public class AIOServiceConsts
    {
        public const string LocalizationSourceName = "AIOService";

        public const string ConnectionStringName = "Default";
        /// <summary>
        /// 业务数据多数据库模式，1-同服务器同用户，2-不同服务器或同服务器不同用户
        /// 1模式查询时在表前加库命限定，直接进行跨库联合查询；
        /// 2模式使用不同的数据库连接，组装数据；
        /// </summary>
        public const int MutiDatabaseModel = 1;
        public static string ConnectionString = "";    //保存宿主表数据库连接字符串，新租户若有新的字符串连接，此属性值不更改
        /// <summary>
        /// 数据库连接集合
        /// </summary>
        public static Dictionary<string, string> ConnStrings = new Dictionary<string, string>();

        public const bool MultiTenancyEnabled = false;
        /// <summary>
        /// 返回数据库连接
        /// </summary>
        /// <param name="connStrName">租户有字符串连接的添加ConnString集合Key值是租户ID，value值是连接字符串。如果没有字符串连接的key值默认为Default</param>
        /// <returns></returns>
        public static string GetConnString(string connStrName)
        {
            if (string.IsNullOrEmpty(connStrName)) return ConnectionString;
            if (ConnStrings.ContainsKey(connStrName)) return ConnStrings[connStrName];
            else return ConnectionString;    //ConnString[ConnectionStringName];
        }
        /// <summary>
        /// 添加数据库连接
        /// </summary>
        /// <param name="connStrName">租户有字符串连接的，传租户ID。没有字符串连接的传Default</param>
        /// <param name="connStr">字符串连接地址</param>
        public static void CacheConnString(string connStrName, string connStr)
        {
            if (!ConnStrings.ContainsKey(connStrName)) ConnStrings.Add(connStrName, connStr);
        }
    }
}
