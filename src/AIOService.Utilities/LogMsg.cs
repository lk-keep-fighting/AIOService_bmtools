using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace AIOService.Utilities
{
   public class LogMsg
    {
        private static readonly object writeFile = new object();
        /// <summary>
        /// 写入错误日志
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="ErrMsg"></param>
        public static void ErrLog(string filePath, string ErrMsg)
        {
            DateTime dt = DateTime.Now;
            string logFilePath = filePath + "\\Log\\" + dt.ToString("yyMMdd");  //文件夹
            StreamWriter streamWriter = null; ;   //写文件
            lock (writeFile)
            {
                try
                {
                    if (!FileHelper.IsFolderExists(logFilePath))
                    {
                        Directory.CreateDirectory(logFilePath);  //创建Log文件夹
                    }
                    string logFile = logFilePath + "\\" + DateTime.Now.ToString("yyMMdd") + ".log";
                    if (streamWriter == null)   //判断文件是否存在
                    {
                        streamWriter = !System.IO.File.Exists(logFile) ? System.IO.File.CreateText(logFile) : System.IO.File.AppendText(logFile);
                    }
                    streamWriter.WriteLine("***********************************************************************");
                    streamWriter.WriteLine(dt.ToString("HH:mm:ss"));
                    streamWriter.WriteLine("输出信息：错误信息");
                    streamWriter.WriteLine(string.Join("\r\n", ErrMsg));   //追加消息
                }
                finally
                {
                    if (streamWriter != null)
                    {
                        streamWriter.Flush();
                        streamWriter.Dispose();
                        streamWriter = null;
                    }
                }
            }
        }
    }
}
