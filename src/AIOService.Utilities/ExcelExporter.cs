using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

namespace AIOService.Utilities
{
    public class ExcelExporter<T>
    {

        /// <summary>
        /// 导出Excel文件
        /// </summary>
        /// <returns></returns>
        /// 
        public static bool GetFileStreamResult(string fileName, string sheetName, IList<T> dtoList, string[] header, Func<T, object>[] propertySelectors)
        {
            try
            {
                byte[] data = ExportExcelStream(sheetName, dtoList, header, propertySelectors);
                using (FileStream fs = new FileStream(fileName, FileMode.Create, FileAccess.Write))
                {
                    fs.Write(data, 0, data.Length);
                    fs.Flush();
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public static byte[] ExportExcelStream(string sheetName, IList<T> dtoList, string[] header, Func<T, object>[] propertySelectors)
        {
            return CreateExcelStream(
                    excelPackage =>
                    {
                        var sheet = excelPackage.Workbook.Worksheets.Add(sheetName);
                        sheet.OutLineApplyStyle = true;
                        AddHeader(sheet, header);
                        AddObjects(sheet, 2, dtoList, propertySelectors);

                        for (var i = 1; i <= header.Length; i++)
                        {
                            sheet.Column(i).AutoFit();
                        }
                    });
        } 

        public static byte[] CreateExcelStream(Action<ExcelPackage> creator)
        {
            using (var excelPackage = new ExcelPackage())
            {
                creator(excelPackage);
                MemoryStream ms = new MemoryStream();
                excelPackage.SaveAs(ms);
                return ms.GetBuffer();
            }
        }

        public static void AddHeader(ExcelWorksheet sheet, params string[] headerTexts)
        {
            if (headerTexts == null || string.IsNullOrEmpty(headerTexts.ToString()))
            {
                return;
            }

            for (var i = 0; i < headerTexts.Length; i++)
            {
                AddHeader(sheet, i + 1, headerTexts[i]);
            }
        }

        public static void AddHeader(ExcelWorksheet sheet, int columnIndex, string headerText)
        {
            sheet.Cells[1, columnIndex].Value = headerText;
            sheet.Cells[1, columnIndex].Style.Font.Bold = true;
        }

        public static void AddObjects<T>(ExcelWorksheet sheet, int startRowIndex, IList<T> items, params Func<T, object>[] propertySelectors)
        {
            if (items == null || items.Count <= 0 || propertySelectors == null || string.IsNullOrEmpty(propertySelectors.ToString()))
            {
                return;
            }

            for (var i = 0; i < items.Count; i++)
            {
                for (var j = 0; j < propertySelectors.Length; j++)
                {
                    sheet.Cells[i + startRowIndex, j + 1].Value = propertySelectors[j](items[i]);
                }
            }
        }

        /// <summary>
        /// 泛型导出Excel
        /// </summary>
        /// <param name="lt">要导出的List集合</param>
        /// <param name="fileName">文件名</param>
        /// <param name="fieldNames">导出的字段名()</param>
        /// <param name="showNames">Excel标题行(需与FieldNames对应)</param>
        /// <returns></returns>
        public static string CreateAdvExcel(IList<T> lt, string fileName, string[] fieldNames, string[] showNames)
        {
            StringBuilder builder = new StringBuilder();
            string name = fileName;
            PropertyInfo[] myPropertyInfo = lt[0].GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            int i = 0, j;
            for (int m = 0; m < fieldNames.Length; m++)
            {
                for (i = 0, j = myPropertyInfo.Length; i < j; i++)
                {
                    PropertyInfo pi = myPropertyInfo[i];
                    string headname = pi.Name;//单元格头部
                    if (headname == fieldNames[m])
                    {
                        builder.Append(showNames[m]);
                        builder.Append("\t");
                    }
                }
            }
            builder.Append("\n");
            //遍历集合生成excel的行集数据
            foreach (T item in lt)
            {
                if (lt == null)
                {
                    continue;
                }
                for (int m = 0; m < fieldNames.Length; m++)
                {
                    for (i = 0, j = myPropertyInfo.Length; i < j; i++)
                    {
                        PropertyInfo pi = myPropertyInfo[i];
                        if (pi.Name == fieldNames[m])
                        {
                            string str = string.Format("{0}", pi.GetValue(item, null)).Replace("\n", "");
                            str = str.Replace("&nbsp", " ");
                            if (str == "")
                            {
                                builder.Append("\t");
                            }
                            else
                            {
                                builder.Append(str + "\t");//横向跳到另一个单元格
                            }
                        }
                    }
                }
                builder.Append("\n");//换行
            }
            StringWriter sw = new StringWriter();
            sw.WriteLine(builder);
            sw.Flush();

            //HttpContext.Current.Response.Clear();
            //// 指定返回的是一个不能被客户端读取的流，必须被下载
            //HttpContext.Current.Response.ContentType = "application/ms-excel";
            //HttpContext.Current.Response.Charset = "UTF-8";
            //HttpContext.Current.Response.Buffer = true;
            //HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("GB2312");
            //HttpContext.Current.Response.AddHeader("Content-Disposition", string.Format("attachment;filename={0}.xls", name));
            //HttpContext.Current.Response.Write(builder);
            //HttpContext.Current.Response.End();
            return builder.ToString();
        }
    }

    public class ExcelExporter
    {

        /// <summary>
        /// 导出Excel文件
        /// </summary>
        /// <returns></returns>
        /// 
        public static bool GetFileStreamResult(string fileName, string sheetName, IList<JObject> dtoList, string[] headerTexts, string[] header)
        {
            try
            {
                byte[] data = ExportExcelStream(sheetName, dtoList, headerTexts, header);
                using (FileStream fs = new FileStream(fileName, FileMode.Create, FileAccess.Write))
                {
                    fs.Write(data, 0, data.Length);
                    fs.Flush();
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public static byte[] ExportExcelStream(string sheetName, IList<JObject> dtoList, string[] headerTexts, string[] header)
        {
            return CreateExcelStream(
                    excelPackage =>
                    {
                        var sheet = excelPackage.Workbook.Worksheets.Add(sheetName);
                        sheet.OutLineApplyStyle = true;
                        AddHeader(sheet, headerTexts);
                        AddObjects(sheet, 2, dtoList, header);

                        for (var i = 1; i <= headerTexts.Length; i++)
                        {
                            sheet.Column(i).AutoFit();
                        }
                    });
        }

        public static byte[] CreateExcelStream(Action<ExcelPackage> creator)
        {
            using (var excelPackage = new ExcelPackage())
            {
                creator(excelPackage);
                MemoryStream ms = new MemoryStream();
                excelPackage.SaveAs(ms);
                return ms.GetBuffer();
            }
        }

        public static void AddHeader(ExcelWorksheet sheet, params string[] headerTexts)
        {
            if (headerTexts == null || string.IsNullOrEmpty(headerTexts.ToString()))
            {
                return;
            }

            for (var i = 0; i < headerTexts.Length; i++)
            {
                AddHeader(sheet, i + 1, headerTexts[i]);
            }
        }

        public static void AddHeader(ExcelWorksheet sheet, int columnIndex, string headerText)
        {
            sheet.Cells[1, columnIndex].Value = headerText;
            sheet.Cells[1, columnIndex].Style.Font.Bold = true;
        }

        public static void AddObjects(ExcelWorksheet sheet, int startRowIndex, IList<JObject> items, string[] header)
        {
            if (items == null || items.Count <= 0 || header == null || header.Length <= 0)
            {
                return;
            }

            for (var i = 0; i < items.Count; i++)
            {
                for (var j = 0; j < header.Length; j++)
                {
                    sheet.Cells[i + startRowIndex, j + 1].Value = items[i][header[j]].ToString();
                }
            }
        }

        /// <summary>
        /// 泛型导出Excel
        /// </summary>
        /// <param name="lt">要导出的List集合</param>
        /// <param name="fileName">文件名</param>
        /// <param name="fieldNames">导出的字段名()</param>
        /// <param name="showNames">Excel标题行(需与FieldNames对应)</param>
        /// <returns></returns>
        //public static string CreateAdvExcel(IList<JObject> lt, string fileName, string[] fieldNames, string[] showNames)
        //{
        //    StringBuilder builder = new StringBuilder();
        //    string name = fileName;
        //    PropertyInfo[] myPropertyInfo = lt[0].GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
        //    int i = 0, j;
        //    for (int m = 0; m < fieldNames.Length; m++)
        //    {
        //        for (i = 0, j = myPropertyInfo.Length; i < j; i++)
        //        {
        //            PropertyInfo pi = myPropertyInfo[i];
        //            string headname = pi.Name;//单元格头部
        //            if (headname == fieldNames[m])
        //            {
        //                builder.Append(showNames[m]);
        //                builder.Append("\t");
        //            }
        //        }
        //    }
        //    builder.Append("\n");
        //    //遍历集合生成excel的行集数据
        //    foreach (T item in lt)
        //    {
        //        if (lt == null)
        //        {
        //            continue;
        //        }
        //        for (int m = 0; m < fieldNames.Length; m++)
        //        {
        //            for (i = 0, j = myPropertyInfo.Length; i < j; i++)
        //            {
        //                PropertyInfo pi = myPropertyInfo[i];
        //                if (pi.Name == fieldNames[m])
        //                {
        //                    string str = string.Format("{0}", pi.GetValue(item, null)).Replace("\n", "");
        //                    str = str.Replace("&nbsp", " ");
        //                    if (str == "")
        //                    {
        //                        builder.Append("\t");
        //                    }
        //                    else
        //                    {
        //                        builder.Append(str + "\t");//横向跳到另一个单元格
        //                    }
        //                }
        //            }
        //        }
        //        builder.Append("\n");//换行
        //    }
        //    StringWriter sw = new StringWriter();
        //    sw.WriteLine(builder);
        //    sw.Flush();

        //    //HttpContext.Current.Response.Clear();
        //    //// 指定返回的是一个不能被客户端读取的流，必须被下载
        //    //HttpContext.Current.Response.ContentType = "application/ms-excel";
        //    //HttpContext.Current.Response.Charset = "UTF-8";
        //    //HttpContext.Current.Response.Buffer = true;
        //    //HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("GB2312");
        //    //HttpContext.Current.Response.AddHeader("Content-Disposition", string.Format("attachment;filename={0}.xls", name));
        //    //HttpContext.Current.Response.Write(builder);
        //    //HttpContext.Current.Response.End();
        //    return builder.ToString();
        //}

    }
}
