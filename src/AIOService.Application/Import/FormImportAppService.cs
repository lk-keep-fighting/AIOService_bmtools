using Abp.UI;
using System;
using System.Collections.Generic;
using System.Text;
using OfficeOpenXml;
using NPOI.HSSF.UserModel;
using System.IO;
using Abp.Domain.Repositories;
using AIOService.Entities;
using System.Linq;
using AIOService.IRepositories;
using Newtonsoft.Json.Linq;
using System.Collections;
using System.Data;
using System.Net;
using AIOService.Utilities;

namespace AIOService
{
    public class FormImportAppService : AIOServiceAppServiceBase, IFormImportAppService
    {
        IRepository<FormField, string> _formFieldRepo;
        IRepository<Form, string> _formRepo;
        IFormDataRepository _formDataRepo;

        public FormImportAppService(IRepository<FormField, string> formFieldRepo, IRepository<Form, string> formRepo, IFormDataRepository formDataRepo)
        {
            _formFieldRepo = formFieldRepo;
            _formRepo = formRepo;
            _formDataRepo = formDataRepo;
        }
        public string FormDataImport(FormImportInputDto input)
        {
            input.UserId = 2;
            input.TenantId = 1;
            if (string.IsNullOrEmpty(input.FormId))
            {
                throw new UserFriendlyException(string.Format("请选择表单！"));
            }
            if (string.IsNullOrEmpty(input.FilePath))
            {
                throw new UserFriendlyException(string.Format("请选择导入文件！"));
            }
            input.FilePath = input.FilePath.Substring(input.FilePath.LastIndexOf("|") + 1);
            string FileExtension = input.FilePath.Substring(input.FilePath.LastIndexOf("."), input.FilePath.Length - input.FilePath.LastIndexOf("."));
            if (FileExtension.ToLower() == ".csv")
                return OpenCSV(input);
            return "只支持.csv文件！";
        }
        #region Excel
        private void LoadExcelData(FormImportInputDto input)
        {

            HSSFWorkbook workbook;
            using (FileStream file = new FileStream(input.FilePath, FileMode.Open, FileAccess.Read))
            {
                workbook = new HSSFWorkbook(file);
            }
            HSSFSheet sheet = workbook.GetSheetAt(0) as HSSFSheet;
            //Excel.Application excel = new Excel.ApplicationClass();
            //try
            //{
            //    if (excel == null)
            //    {
            //        throw new UserFriendlyException(string.Format("无法打开Excel文件，请检查服务器是否安装Excel！"));
            //    }
            //      excel.Visible = false;
            //     excel.UserControl = true;
            //    Excel.Workbook wb = excel.Application.Workbooks.Open(input.FilePath);
            //    Excel.Worksheet ws = (Excel.Worksheet)wb.Worksheets.get_Item(1);
            //    int columnsint = ws.UsedRange.Cells.Columns.Count; //得到列数
            //    int rowsint = ws.UsedRange.Cells.Rows.Count; //得到行数   
            //    //var f
            //}
            //catch (Exception ex)
            //{
            //}
        }
        #endregion

        #region CSV
        /// <summary>
        /// 打开CSV 文件
        /// </summary>
        /// <param name="fileName">文件全名</param>
        /// <returns>DataTable</returns>
        public string OpenCSV(FormImportInputDto input)
        {
            return OpenOperateCSV(input, 0, 0, 0, 0, true);
        }
        /// <summary>
        /// 打开CSV 文件
        /// </summary>
        /// <param name="fileName">文件全名</param>
        /// <param name="firstRow">开始行</param>
        /// <param name="firstColumn">开始列</param>
        /// <param name="getRows">获取多少行</param>
        /// <param name="getColumns">获取多少列</param>
        /// <param name="haveTitleRow">是有标题行</param>
        /// <returns>DataTable</returns>
        public string OpenOperateCSV(FormImportInputDto input, Int16 firstRow = 0, Int16 firstColumn = 0, Int16 getRows = 0, Int16 getColumns = 0, bool haveTitleRow = true)
        {
            string TableName = "", Key = "_id";    //表名
            bool IsKey = false, IsFileClmKey = false;   //主键是否有值
            int IsFileClmKeyIndex = 0;
            ArrayList IsRep = new ArrayList();  //是否重复字段
            ArrayList KeyList = new ArrayList();  //主键是否重复
            List<JObject> sysColumns = null;
            JObject Column = null;
            int index = 0;
            try
            {
                System.Net.WebClient myWebClient = new System.Net.WebClient();
                myWebClient.Encoding = Encoding.UTF8; //Encoding.UTF8;
                myWebClient.Proxy = null;
                ServicePointManager.DefaultConnectionLimit = 100;  //设置对象允许最大并发连接数
                Stream stream = myWebClient.OpenRead(input.FilePath);
                StreamReader sr = new StreamReader(stream, Encoding.GetEncoding("UTF-8"));  // Encoding.GetEncoding("UTF-8")
                //记录每次读取的一行记录
                string strLine = "";
                //记录每行记录中的各字段内容
                string[] aryLine;
                //标示列数
                int columnCount = 0;
                //是否已建立了表的字段
                bool bCreateTableColumns = false;
                //第几行
                int iRow = 1;
                //去除无用行
                if (firstRow > 0)
                {
                    for (int i = 1; i < firstRow; i++)
                    {
                        sr.ReadLine();
                    }
                }
                //获取表
                var Form = _formDataRepo.GetPermissionData("aioform", "tablename,primarykey,typeid", " ID='" + input.FormId + "' and IsDeleted='0' ", input.TenantId);
                if (Form == null || Form.Count == 0) throw new UserFriendlyException(string.Format("未找到此表单信息！"));
                TableName = (Form[0]["tablename"] ?? "").ToString();   //表名
                if ((Form[0]["typeid"] ?? "").ToString().ToLower() == "f0")   //自建
                {
                    if (!string.IsNullOrEmpty((Form[0]["primarykey"] ?? "").ToString()))
                        Key = (Form[0]["primarykey"] ?? "").ToString();    //主键
                }
                else if ((Form[0]["typeid"] ?? "").ToString().ToLower() == "f1")  //映射表
                {
                    Key = (Form[0]["primarykey"] ?? "").ToString();    //主键
                }
                else
                {
                    throw new UserFriendlyException(string.Format("不支持此表单导入功能！"));
                }
                sysColumns = _formDataRepo.TableSysColumns((Form[0]["tablename"] ?? "").ToString(), "", input.TenantId);
                //获取字段
                var ff = _formDataRepo.GetPermissionData("aioformfield", "", " FormId='" + input.FormId + "' and IsDeleted='0' ", input.TenantId);
                if (ff == null || ff.Count == 0) throw new UserFriendlyException(string.Format("未找到此表单相关列信息！"));
                List<ImportField> list = new List<ImportField>();
                List<ImportField> importFields = new List<ImportField>();
                StringBuilder Sql = null; string value = string.Empty;
                int keyCount = 0, UniqueCount = 0;
                string UniqueName = "", KeyName = "";
                JObject jObject = null;
                DataTable dt = new DataTable();
                if ((Form[0]["typeid"] ?? "").ToString().ToLower() == "f0")
                {
                    dt.Columns.Add("CreatorUserId", typeof(System.Int64));
                    dt.Columns.Add("ModifierUserId", typeof(System.Int64));
                    dt.Columns.Add("CreationTime", typeof(System.DateTime));
                    dt.Columns.Add("ModificationTime", typeof(System.DateTime));
                    dt.Columns.Add("IsDeleted", typeof(System.Boolean));
                }
                DataRow dr;
                //逐行读取CSV中的数据
                while ((strLine = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrEmpty(strLine.Trim())) continue;  //获取空数据
                                                                         //4种编码  
                    aryLine = SplitStr(strLine); //获取列
                    if (aryLine == null || aryLine.Length == 0) throw new UserFriendlyException(string.Format("未获取到相关列！"));
                    if (bCreateTableColumns == false)
                    {
                        bCreateTableColumns = true;
                        columnCount = aryLine.Length;

                        //创建列
                        for (int i = firstColumn; i < (getColumns == 0 ? columnCount : firstColumn + getColumns); i++)
                        {
                            string FieldName = aryLine[i];
                            if (string.IsNullOrEmpty(FieldName)) continue;


                            jObject = null;
                            foreach (JObject j in ff)
                            {
                                if ((j["relatype"] ?? "").ToString() == "2")   //关联显示字段
                                    continue;
                                if (j["name"].ToString().ToLower().Equals(FieldName.ToLower()) || j["dataindex"].ToString().ToLower().Equals(FieldName.ToLower()))
                                {
                                    Column = sysColumns.FirstOrDefault(k => k.Property("name").Value.ToString().ToLower() == j["dataindex"].ToString().ToLower());
                                    if (Column == null)
                                    {
                                        throw new UserFriendlyException(string.Format("文件中,此列[" + FieldName + "]在实际表中不存在！"));
                                    }
                                    //表示映射表，自增长列
                                    if ((Form[0]["typeid"] ?? "").ToString().ToLower() == "f1" && !string.IsNullOrEmpty(Key) && Key.Equals(FieldName))
                                    {
                                        if (((Column.Property("colstat").Value ?? "").ToString() == "1" || (Column.Property("colstat").Value ?? "").ToString() == "4") && (Column.Property("colstat").Value ?? "").ToString() == "int")
                                        {
                                            continue;
                                        }
                                    }
                                    jObject = j;
                                    break;
                                }
                            }
                            if (jObject == null) continue; //throw new UserFriendlyException(string.Format("此表单[" + Form.Name + "],未检测出此列[" + aryLine[i] + "]信息！"));

                            if ((jObject["relatype"] ?? "").ToString() == "2") continue;   //-关联显示字段
                            if (FieldName.ToLower() == Key.ToLower()) { IsFileClmKey = true; IsFileClmKeyIndex = i; continue; };  //主键
                            if (IsRep.IndexOf((jObject["dataindex"] ?? "").ToString()) > -1)
                            {
                                throw new UserFriendlyException(string.Format("文件中,此列[" + FieldName + "]重复，检查文件中的列是否还存在指向[" + jObject["dataindex"] + "]字段"));
                            }
                            list.Add(new ImportField()
                            {
                                Id = (jObject["id"] ?? "").ToString(),
                                DataIndex = (jObject["dataindex"] ?? "").ToString(),
                                DataType = (jObject["datatype"] ?? "").ToString() == "" ? 0 : Convert.ToInt32((jObject["datatype"] ?? "").ToString()),
                                DefaultValue = (jObject["defaultvalue"] ?? "").ToString(),
                                FormId = (jObject["formid"] ?? "").ToString(),
                                Name = (jObject["name"] ?? "").ToString(),
                                NameSql = (jObject["namesql"] ?? "").ToString(),
                                RelaFieldId = (jObject["relafieldid"] ?? "").ToString(),
                                RelaTable = (jObject["relatable"] ?? "").ToString(),
                                RelaType = (jObject["relatype"] ?? "").ToString(),
                                isUnique = Convert.ToBoolean((jObject["isunique"].ToString() == "1").ToString()),
                                Type = (jObject["type"] ?? "").ToString(),
                                Level = 0,  //级别
                                index = i
                            });
                            //if ((Form[0]["typeid"] ?? "").ToString().ToLower() == "f1")
                            //{
                            switch ((Column.Property("columtype").Value ?? "").ToString().ToLower())
                            {
                                case "int":
                                    dt.Columns.Add((jObject["dataindex"] ?? "").ToString(), typeof(System.Int32));
                                    break;
                                case "datetime":
                                    dt.Columns.Add((jObject["dataindex"] ?? "").ToString(), typeof(System.DateTime));
                                    break;
                                case "long":
                                    dt.Columns.Add((jObject["dataindex"] ?? "").ToString(), typeof(System.Int64));
                                    break;
                                case "datetime2":
                                    dt.Columns.Add((jObject["dataindex"] ?? "").ToString(), typeof(System.DateTime));
                                    break;
                                case "date":
                                    dt.Columns.Add((jObject["dataindex"] ?? "").ToString(), typeof(System.DateTime));
                                    break;
                                case "bit":
                                    dt.Columns.Add((jObject["dataindex"] ?? "").ToString(), typeof(System.BitConverter));
                                    break;
                                case "bigint":
                                    dt.Columns.Add((jObject["dataindex"] ?? "").ToString(), typeof(System.Int64));
                                    break;
                                case "float":
                                    dt.Columns.Add((jObject["dataindex"] ?? "").ToString(), typeof(System.Double));
                                    break;
                                case "money":
                                    dt.Columns.Add((jObject["dataindex"] ?? "").ToString(), typeof(System.Double));
                                    break;
                                default:
                                    dt.Columns.Add((jObject["dataindex"] ?? "").ToString());
                                    break;
                            }
                            //}
                            //else dt.Columns.Add((jObject["dataindex"] ?? "").ToString());
                            IsRep.Add((jObject["dataindex"] ?? "").ToString());
                        }

                        //获取需要赋值的列，并此列不存在文件中
                        foreach (JObject j in ff)
                        {
                            if (IsRep.IndexOf((j["dataindex"] ?? "").ToString()) == -1 && (j["dataindex"] ?? "").ToString().ToLower() != Key.ToLower())
                            {
                                if ((j["isunique"] ?? "").ToString().ToLower() == "true" || (j["type"] ?? "").ToString() == "time" || (j["type"] ?? "").ToString() == "date" || (j["required"] ?? "").ToString().ToLower() == "true" || (j["defaultvalue"] ?? "").ToString() != "")
                                {
                                    Column = sysColumns.FirstOrDefault(k => k.Property("name").Value.ToString().ToLower() == j["dataindex"].ToString().ToLower());
                                    if (Column == null)
                                    {
                                        continue;
                                    }
                                    importFields.Add(new ImportField()
                                    {
                                        Id = (j["id"] ?? "").ToString(),
                                        DataIndex = (j["dataindex"] ?? "").ToString(),
                                        DataType = (j["datatype"] ?? "").ToString() == "" ? 0 : Convert.ToInt32((j["datatype"] ?? "").ToString()),
                                        DefaultValue = (j["defaultvalue"] ?? "").ToString(),
                                        FormId = (j["formid"] ?? "").ToString(),
                                        Name = (j["name"] ?? "").ToString(),
                                        NameSql = (j["namesql"] ?? "").ToString(),
                                        RelaFieldId = (j["relafieldid"] ?? "").ToString(),
                                        RelaTable = (j["relatable"] ?? "").ToString(),
                                        RelaType = (j["relatype"] ?? "").ToString(),
                                        isUnique = Convert.ToBoolean((jObject["isunique"].ToString() == "1").ToString()),
                                        Type = (j["type"] ?? "").ToString(),
                                        Level = 0,  //级别
                                        index = 0
                                    });
                                    //if ((Form[0]["typeid"] ?? "").ToString().ToLower() == "f1")
                                    //{
                                    switch ((Column.Property("columtype").Value ?? "").ToString().ToLower())
                                    {
                                        case "int":
                                            dt.Columns.Add((j["dataindex"] ?? "").ToString(), typeof(System.Int32));
                                            break;
                                        case "datetime":
                                            dt.Columns.Add((j["dataindex"] ?? "").ToString(), typeof(System.DateTime));
                                            break;
                                        case "long":
                                            dt.Columns.Add((j["dataindex"] ?? "").ToString(), typeof(System.Int64));
                                            break;
                                        case "datetime2":
                                            dt.Columns.Add((j["dataindex"] ?? "").ToString(), typeof(System.DateTime));
                                            break;
                                        case "date":
                                            dt.Columns.Add((j["dataindex"] ?? "").ToString(), typeof(System.DateTime));
                                            break;
                                        case "bit":
                                            dt.Columns.Add((j["dataindex"] ?? "").ToString(), typeof(System.BitConverter));
                                            break;
                                        case "bigint":
                                            dt.Columns.Add((j["dataindex"] ?? "").ToString(), typeof(System.Int64));
                                            break;
                                        case "float":
                                            dt.Columns.Add((j["dataindex"] ?? "").ToString(), typeof(System.Double));
                                            break;
                                        case "money":
                                            dt.Columns.Add((j["dataindex"] ?? "").ToString(), typeof(System.Double));
                                            break;
                                        default:
                                            dt.Columns.Add((j["dataindex"] ?? "").ToString());
                                            break;
                                    }
                                    //}
                                    //else dt.Columns.Add((j["dataindex"] ?? "").ToString());
                                }
                            }
                        }
                        //if (!dt.Columns.Contains(Key))
                        //{
                        //    dt.Columns.Add(Key);
                        //}
                        bCreateTableColumns = true;
                        if (haveTitleRow == true)
                        {
                            continue;
                        }
                    }
                    if (list.Count == 0) throw new UserFriendlyException(string.Format("文件中的列和当前表单的列未匹配！"));
                    Sql = new StringBuilder();
                    dr = dt.NewRow();
                    foreach (ImportField ImF in list)
                    {
                        value = aryLine[ImF.index].Replace("\"", "").Replace("\t", "").Replace("'", "\"");
                        if (ImF.DataIndex.ToLower().Equals(Key.ToLower()))
                        {
                            IsKey = true;
                            if ((Form[0]["typeid"] ?? "").ToString() == "f1" && string.IsNullOrEmpty(value))
                            {
                                throw new UserFriendlyException(string.Format("映射表，第" + (iRow + 1) + "行" + ImF.index + "列，主键值不允许为空！"));
                            }
                            if (!string.IsNullOrEmpty(value))
                            {
                                var obj = _formDataRepo.GetPermissionData(TableName, Key, (" " + Key + "='" + value + "'"), input.TenantId);
                                if (obj != null && obj.Count > 0) { keyCount += 1; KeyName = ImF.Name; break; };  //表示已经存在
                                if (KeyList.IndexOf(value) > -1) { keyCount += 1; KeyName = ImF.Name; break; };  //表示已经存在
                                KeyList.Add(value);
                            }
                            if (ImF.Type == "num") { value = DateTime.Now.ToString("yyMMddHHmmssfff") + (iRow + 1) + (ImF.index + 1); dr[Key] = value; }
                            else dr[Key] = string.IsNullOrEmpty(value) ? Guid.NewGuid().ToString() : value;
                        }
                        else
                        {

                            if (!string.IsNullOrEmpty(ImF.DefaultValue) && string.IsNullOrEmpty(value))   //是否默认值
                            {
                                Sql.Append("," + ImF.DataIndex);
                                dr[ImF.DataIndex] = ImF.DefaultValue;
                            }
                            else
                            {
                                if (ImF.isUnique && !string.IsNullOrEmpty(value))   //是否唯一值
                                {   //需判断
                                    var obj = _formDataRepo.GetPermissionData(TableName, Key, (" " + ImF.DataIndex + "='" + value + "'"), input.TenantId);
                                    if (obj != null && obj.Count > 0) { UniqueCount += 1; UniqueName = ImF.Name; break; };  //表示已经存在
                                }
                                Sql.Append("," + ImF.DataIndex);
                                if (ImF.Type == "num")
                                {
                                    try
                                    {
                                        dr[ImF.DataIndex] = double.Parse(value);
                                    }
                                    catch
                                    {
                                        dr[ImF.DataIndex] = "0";
                                    }
                                }
                                else if (ImF.Type == "date" || ImF.Type == "time")
                                {
                                    try
                                    {
                                        dr[ImF.DataIndex] = DateTime.Parse(value);
                                    }
                                    catch
                                    {
                                        dr[ImF.DataIndex] = DateTime.Now;
                                    }
                                }
                                else { dr[ImF.DataIndex] = value; }
                            }
                        }

                    }
                    if (!IsKey && IsFileClmKey)
                    {
                        value = aryLine[IsFileClmKeyIndex].Replace("\"", "").Replace("\t", "");
                        if (string.IsNullOrEmpty(value)) value = Guid.NewGuid().ToString();
                        else
                        {
                            //需判断
                            var obj = _formDataRepo.GetPermissionData(TableName, Key, (" " + Key + "='" + value + "'"), input.TenantId);
                            if (obj != null && obj.Count > 0) { UniqueCount += 1; UniqueName = Key; break; };  //表示已经存在
                        }
                        Sql.Append("," + Key);
                        dr[Key] = value;
                    }
                    if (importFields.Count > 0)
                    {
                        foreach (ImportField imf in importFields)
                        {
                            //关联字段是否存在默认值
                            if (imf.DataIndex == "1" && string.IsNullOrEmpty(imf.DefaultValue)) { continue; }  //判断关联字段是否存在默认值
                            Sql.Append("," + imf.DataIndex);
                            if (!string.IsNullOrEmpty(imf.DefaultValue)) { dr[imf.DataIndex] = imf.DefaultValue; }  //是否存在默认值
                            else
                            {
                                if (!IsKey && imf.DataIndex.ToLower() == Key.ToLower()) IsKey = true;
                                if (imf.Type == "num") { dr[imf.DataIndex] = "0"; }
                                else if (imf.Type == "date" || imf.Type == "time") { dr[imf.DataIndex] = DateTime.Now; }
                                else { dr[imf.DataIndex] = Guid.NewGuid(); }
                            }
                        }
                    }
                    if (!IsKey && !IsFileClmKey)  //主键不存在列中，自动生成
                    {
                        switch ((Form[0]["typeid"] ?? "").ToString().ToLower())
                        {
                            case "f0":
                                if (!dt.Columns.Contains(Key)) dt.Columns.Add(Key);
                                Sql.Append("," + Key);
                                dr[Key] = Guid.NewGuid();
                                break;
                            case "f1":
                                var obj = sysColumns.FirstOrDefault(k => (k.Property("name").Value ?? "").ToString().ToLower() == Key);
                                if ((obj.Property("columtype").Value ?? "").ToString() == "int")
                                {
                                    //自增长列
                                    if (((obj.Property("colstat").Value ?? "").ToString() == "1" || (obj.Property("colstat").Value ?? "").ToString() == "4"))
                                    {
                                    }
                                    else   //不是自增长
                                    {

                                        switch ((obj.Property("columtype").Value ?? "").ToString().ToLower())
                                        {
                                            case "int":
                                                if (!dt.Columns.Contains(Key))
                                                {
                                                    dt.Columns.Add(Key, typeof(System.Int32));
                                                }
                                                dr[Key] = Convert.ToInt32(DateTime.Now.ToString("yyMMddhhmm")) + (index + 1);
                                                break;
                                            case "datetime":
                                                if (!dt.Columns.Contains(Key))
                                                {
                                                    dt.Columns.Add(Key, typeof(System.DateTime));
                                                }
                                                break;
                                            case "long":
                                                if (!dt.Columns.Contains(Key))
                                                {
                                                    dt.Columns.Add(Key, typeof(System.Int64));
                                                }
                                                dr[Key] = Convert.ToInt64(DateTime.Now.ToString("yyMMddhhmm")) + (index + 1);
                                                break;
                                            case "datetime2":
                                                if (!dt.Columns.Contains(Key))
                                                {
                                                    dt.Columns.Add(Key, typeof(System.DateTime));
                                                }
                                                break;
                                            case "date":
                                                if (!dt.Columns.Contains(Key))
                                                {
                                                    dt.Columns.Add(Key, typeof(System.DateTime));
                                                }
                                                break;
                                            case "bit":
                                                if (!dt.Columns.Contains(Key))
                                                {
                                                    dt.Columns.Add(Key, typeof(System.BitConverter));
                                                }
                                                break;
                                            case "bigint":
                                                if (!dt.Columns.Contains(Key))
                                                {
                                                    dt.Columns.Add(Key, typeof(System.Int64));
                                                }
                                                break;
                                            case "float":
                                                if (!dt.Columns.Contains(Key))
                                                {
                                                    dt.Columns.Add(Key, typeof(System.Double));
                                                }
                                                break;
                                            case "money":
                                                if (!dt.Columns.Contains(Key))
                                                {
                                                    dt.Columns.Add(Key, typeof(System.Double));
                                                }
                                                break;
                                            default:
                                                if (!dt.Columns.Contains(Key))
                                                {
                                                    dt.Columns.Add(Key);
                                                }
                                                dr[Key] = DateTime.Now.ToString("yyMMddhhmmssfff") + (index + 1);
                                                break;
                                        }
                                        Sql.Append("," + Key);
                                        index++;
                                        //dr[Key] =  Convert.ToInt32(DateTime.Now.ToString("yyMMddhhmmssfff")) + (iRow + 1);
                                    }
                                }
                                else if ((obj.Property("columtype").Value ?? "").ToString() == "nvarchar" || (obj.Property("columtype").Value ?? "").ToString() == "varchar")
                                {
                                    double prec = 0;
                                    double.TryParse((obj.Property("prec").Value ?? "").ToString(), out prec);
                                    if (prec >= 36 || prec == -1)  //大于36表示nvarchar（36）或varchar(36),等于-1 表示max
                                    {
                                        if (!dt.Columns.Contains(Key))
                                        {
                                            dt.Columns.Add(Key);
                                            //switch ((obj.Property("columtype").Value ?? "").ToString().ToLower())
                                            //    {
                                            //        case "int":
                                            //            dt.Columns.Add(Key, typeof(System.Int32));
                                            //            break;
                                            //        case "datetime":
                                            //            dt.Columns.Add(Key, typeof(System.DateTime));
                                            //            break;
                                            //        case "long":
                                            //            dt.Columns.Add(Key, typeof(System.Int64));
                                            //            break;
                                            //        case "datetime2":
                                            //            dt.Columns.Add(Key, typeof(System.DateTime));
                                            //            break;
                                            //        case "date":
                                            //            dt.Columns.Add(Key, typeof(System.DateTime));
                                            //            break;
                                            //        case "bit":
                                            //            dt.Columns.Add(Key, typeof(System.BitConverter));
                                            //            break;
                                            //        case "bigint":
                                            //            dt.Columns.Add(Key, typeof(System.Int64));
                                            //            break;
                                            //        case "float":
                                            //            dt.Columns.Add(Key, typeof(System.Double));
                                            //            break;
                                            //        case "money":
                                            //            dt.Columns.Add(Key, typeof(System.Double));
                                            //            break;
                                            //        default:
                                            //            dt.Columns.Add(Key);
                                            //            break;
                                            //    }
                                        }
                                        Sql.Append("," + Key);
                                        dr[Key] = Guid.NewGuid();
                                    }
                                    else
                                    {
                                        throw new UserFriendlyException(string.Format("导入失败, 映射表，请提供主键值！"));
                                    }
                                }
                                else
                                {
                                    throw new UserFriendlyException(string.Format("导入失败, 映射表，请提供主键值！"));
                                }
                                break;
                        }

                    }
                    if (Sql.Length > 0)
                    {
                        if ((Form[0]["typeid"] ?? "").ToString().ToLower() == "f0")
                        {
                            dr["CreatorUserId"] = input.UserId;
                            dr["ModifierUserId"] = input.UserId;
                            dr["CreationTime"] = DateTime.Now;
                            dr["ModificationTime"] = DateTime.Now;
                            dr["IsDeleted"] = "false";
                        }
                        dt.Rows.Add(dr);
                    }
                    iRow = iRow + 1;
                    if (getRows > 0)
                    {
                        if (iRow > getRows)
                        {
                            break;
                        }
                    }
                }
                sr.Close();
                sr.Dispose();
                stream.Close();
                stream.Dispose();
                string Mssg = "";
                bool result = _formDataRepo.ExecuteSqlBulkCopyTran(dt, TableName, sysColumns, input.TenantId, out Mssg);
                if (!result) throw new UserFriendlyException(string.Format("导入失败, " + Mssg + ""));
                string Msg = "";
                if (result) Msg += " 成功导入[" + dt.Rows.Count + "]条。 ";
                if (keyCount > 0 || UniqueCount > 0) Msg += " 其中";
                if (keyCount > 0) Msg += "" + KeyName + "重复[" + keyCount + "]条";
                if (UniqueCount > 0) Msg += "" + UniqueName + "重复[" + UniqueCount + "]条";
                if (keyCount > 0 || UniqueCount > 0) Msg += "，未导入";
                return Msg;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(string.Format("导入异常, " + ex.Message), ex.StackTrace);
            }
        }
        #endregion

        public string[] SplitStr(string strdata)
        {
            ArrayList cells = new ArrayList();
            string str = "";
            bool flag = false;
            //strdata = strdata.Replace("\r", "");
            for (int i = 0; i < strdata.Length; i++)
            {
                char ch = strdata[i];
                if (ch == '\r')
                {
                    cells.Add(str);
                    str = "";
                }
                else if (ch == ',')
                {
                    if (!flag)
                    {
                        cells.Add(str);
                        str = "";
                    }
                    else
                        str += ch;
                }
                else if (ch == '\"')
                {
                    if ((++i < strdata.Length) && strdata[i] == '\"')
                    {
                        str += strdata[i];
                    }
                    else
                    {
                        --i;
                        flag = flag ? false : true;
                    }
                }
                else
                {
                    str += ch;
                }
                if (i + 1 == strdata.Length) { cells.Add(str); break; }
                { }
            }
            return (string[])cells.ToArray(typeof(string));
        }

    }

    public class ImportField
    {
        public string Id { get; set; }
        public string FormId { get; set; }
        public string DataIndex { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string DefaultValue { get; set; }
        public int DataType { get; set; }
        public string RelaType { get; set; }
        public string RelaFieldId { get; set; }
        public string RelaTable { get; set; }
        public string NameSql { get; set; }
        public int Level { get; set; }      //关联级别
        public string TableName { get; set; }  //关联表名
        public string[] LevelDataIndex { get; set; } //关联的字段
        public int index { get; set; }
        public bool Required { get; set; }   //是否必选
        /// <summary>
        /// 是否唯一值，默认（false）
        /// </summary>
        public bool isUnique { get; set; }
    }

}
