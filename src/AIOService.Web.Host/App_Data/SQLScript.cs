using AIOService.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AIOService.Web.Host
{
    public class SQLScript
    {
        #region 执行sql脚本
        public string SqlScriptFilePath = "\\MigrationScripts";   //获取执行sql脚本的文件夹
        public  string MovePath = "\\Back";   //移除文件路径
        public string ConnStr = "";    //数据库连接
        /// <summary>
        /// 
        /// </summary>
        /// <param name="WebRootPath">程序路径</param>
        /// <param name="connStr">数据库连接</param>
        public SQLScript(string WebRootPath,string connStr) {
            SqlScriptFilePath = WebRootPath + SqlScriptFilePath;
            MovePath = SqlScriptFilePath + MovePath;
            ConnStr = connStr; 
        }
        /// <summary>
        /// 执行脚本入口
        /// </summary>
        public void SqlStartup()
        {
            if (FileHelper.IsFolderExists(SqlScriptFilePath))  //判断MigrationScripts是否存在
            {
                List<FileInfo> lst = new List<FileInfo>();
                List<FileInfo> lstFiles = FileHelper.getFile(SqlScriptFilePath, ".sql", lst);  //获取所有.sql文件
                if (lstFiles != null && lstFiles.Count > 0)
                {
                    string connDbName = "";
                    string[] dbNameLists = ConnStr.Split(";");
                    if (dbNameLists != null && dbNameLists.Length > 0)
                    {
                        foreach (var name in dbNameLists)
                        {
                            if (name.ToLower().Contains("database="))
                            {
                                connDbName = name.Split("=")[1];
                                break;
                            }
                            continue;
                        }
                    }
                    if ((connDbName ?? "") != "" && connDbName.Length > 0)
                        ModifyDataBaseScript(connDbName, ConnStr, lstFiles);    //更新数据库脚本
                }
            }
        }
        /// <summary>
        /// 更新数据库脚本.sql文件
        /// </summary>
        /// <returns></returns>
        public void ModifyDataBaseScript(string dbName, string connStr, List<FileInfo> lstFiles)
        {
            ArrayList alSql = null;
            foreach (FileInfo shpFile in lstFiles)
            {
                alSql = new ArrayList();
                using (StreamReader rs = new StreamReader(SqlScriptFilePath + "\\" + shpFile.Name, System.Text.Encoding.Default))
                {//注意编码
                    string commandText = "use " + dbName + "\r\n";    //指向目标数据库
                    string varLine = "";
                    while (rs.Peek() > -1)
                    {
                        varLine = rs.ReadLine();
                        if (varLine == "") { continue; }
                        if (varLine != "GO" && varLine != "go")
                        {
                            commandText += varLine;
                            commandText += "\r\n";
                        }
                        else
                        {
                            alSql.Add(commandText);
                            commandText = "";
                        }
                    }
                    rs.Dispose();
                    rs.Close();
                }
                string errMsg = "";
                bool IsTrue = SQLHelper.ExecuteCommand(alSql, connStr, out errMsg);   //执行SQL脚本
                string MoveFileName = DateTime.Now.ToString("yyMMddHHmmssfff") + shpFile.Name;  //移除文件名
                if (!FileHelper.IsFolderExists(MovePath))   //判断移除的文件夹Back是否存在，不存在则创建
                {
                    Directory.CreateDirectory(MovePath);  //创建Back文件夹
                }
                FileHelper.MoveFile(shpFile, MovePath, (MoveFileName));   //移除文件。不管是否执行成功都移除
                if (!IsTrue)   //sql脚本执行失败，写入异常日志
                {   //写入错误日志
                    LogMsg.ErrLog(SqlScriptFilePath, "(" + MoveFileName + ")文件执行异常:" + errMsg);    //写入错误日志
                }
            }
        }
        #endregion


    }
}
