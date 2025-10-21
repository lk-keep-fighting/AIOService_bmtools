using System;
using System.Collections.Generic;
using System.Text;
using Abp.UI;
using AIOService.Utilities;
using System.IO;
using AIOService.IRepositories;
using System.Management;
using System.Net.NetworkInformation;

namespace AIOService.Registration
{
    public class ServiceRegAppService : AIOServiceAppServiceBase, IServiceRegAppService
    {
        IFormRepository _formRepository;
        public ServiceRegAppService(IFormRepository formRepository)
        {
            _formRepository = formRepository;
        }
        #region 通过配置获取的方法
        /// <summary>
        /// 通过服务配置api，获取机器码
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public string MachineCode(MachineCodeDto input)
        {
            //try
            //{
            //   string aa= new ManagementPath().Path;
            //    ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PhysicalMedia");
            //    String hardDiskID = null;
            //    foreach (ManagementObject mo in searcher.Get())
            //    {
            //        hardDiskID = mo["SerialNumber"].ToString().Trim();
            //        break;
            //    }
            //    return hardDiskID;
            //}
            //catch (Exception ex)
            //{
            //    throw new UserFriendlyException(string.Format(ex.Message));
            //}
           return GetCpuID();
        }
        /// <summary>
        /// 获取注册码
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public string ObtainRegistrationCode(ObRegCodeDto input)
        {
            return ObtainGenerateRegCode(new ObtainRegCodeDto {FormTotal=input.FormTotal,MachineCode=input.MachineCode,
            RegDate=input.RegDate,regType=input.regType});
        }
        /// <summary>
        /// 本服务注册
        /// </summary>
        /// <param name="input">注册码</param>
        /// <returns></returns>
        public string LocalServiceReg(ServiceCodeDto input)
        {
            try
            {
                ServiceRegister(new RegCodeDto() { RegCode = input.RegCode });
                return "注册成功";
            }
            catch(Exception ex)
            {
                return ex.Message;
            }
        }
        #endregion

        #region  实际获取的方法
        /// <summary>
        /// 获取机器码
        /// </summary>
        /// <returns></returns>
        public string GetMainHardDiskId()
        {
            //try
            //{
            //    ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PhysicalMedia");
            //    String hardDiskID = null;
            //    foreach (ManagementObject mo in searcher.Get())
            //    {
            //        hardDiskID = mo["SerialNumber"].ToString().Trim();
            //        break;
            //    }
            //    return hardDiskID;
            //}
            //catch(Exception ex)
            //{
            //    throw new UserFriendlyException(string.Format(ex.Message));
            //}
            try
            {
                return GetCpuID();
            }
            catch
            {
                throw new UserFriendlyException(string.Format("获取机器码异常,请确认服务器是否安装.net Framework 4.5或以上版本！"));
            }
        }
        /// <summary>
        /// 获取注册码
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public string ObtainGenerateRegCode(ObtainRegCodeDto input)
        {
            if (input == null) throw new UserFriendlyException(string.Format("请提供注册日期和表单使用最大总数！"));
            //if (input.FormTotal<=0) throw new UserFriendlyException(string.Format("表单使用最大总数必须大于0！"));
            if (input.RegDate == null) throw new UserFriendlyException(string.Format("注册日期不正确！"));
            if (DateTime.Compare(Convert.ToDateTime(input.RegDate.ToString("yyyy-MM-dd")), Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"))) < 1) throw new UserFriendlyException(string.Format("注册日期必须大于当天(" + DateTime.Now.ToString("yyyy-MM-dd") + ")！"));
            string MachineCode = "";
            if (input.regType == RegType.m)   //本服务注册码获取
            {
                // MachineCode = GetMainHardDiskId();  //获取机器码
                MachineCode = GetCpuID();    //获取CPU
            }
            else
            {
                if (string.IsNullOrEmpty(input.MachineCode) || input.MachineCode == "error") throw new UserFriendlyException(string.Format("请提供机器码！"));
                MachineCode = input.MachineCode;
            }
            try
            {
                //string DiskId = GetMainHardDiskId();  //获取机器码
                //加密，根据注册时间_表单注册总数，获取注册码
                //input.FormTotal 表单总数0-通用注册 -1或>0，AIO系统，注册码加AIO前缀用于区分
                string RegCode = "";
                if (input.FormTotal == 0)  //通用注册
                {
                    RegCode = DESCryptoService.Encrypt(input.RegDate.ToString("yyyy-MM-dd"), MachineCode);
                    //return RegCode;
                }
                else
                    RegCode = "AIO" + DESCryptoService.Encrypt(input.RegDate.ToString("yyyy-MM-dd") + "_" + input.FormTotal.ToString(), MachineCode);
                return RegCode;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(string.Format("获取注册码异常:" + ex.Message));
            }
        }
        /// <summary>
        /// 注册
        /// </summary>
        /// <returns></returns>
        public bool ServiceRegister(RegCodeDto input)
        {
            if (input == null || string.IsNullOrEmpty(input.RegCode)) throw new UserFriendlyException(string.Format("请提供注册码！"));
            string MachineCode = GetCpuID(); // GetMainHardDiskId();  //获取机器码

            string aioRegCode = "";
            if (input.RegCode.Length > 2)
            {
                aioRegCode = input.RegCode.Substring(0, 3);
            }
            //表示AIO注册码
            if (aioRegCode == "AIO")
            {
                string DecryptCode = DESCryptoService.Decrypt(input.RegCode.Substring(3, input.RegCode.Length - 3), MachineCode);   //解密，判断格式是否正确
                if (DecryptCode == "error")
                {
                    throw new UserFriendlyException(string.Format("注册码无效！"));
                }
                string[] split = DecryptCode.Split("_");   //分解
                if (split == null || split.Length != 2) throw new UserFriendlyException(string.Format("提供的注册码无效，请检查！"));
                try
                {
                    if (DateTime.Compare(Convert.ToDateTime(split[0]), Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"))) < 1)
                    {
                        throw new UserFriendlyException(string.Format("注册码无效或已过期！"));
                    }
                    int FormTotal = 0;
                    if (!int.TryParse(split[1], out FormTotal))
                    {
                        throw new UserFriendlyException(string.Format("提供的注册码无效，请检查！"));
                    }
                }
                catch
                {
                    throw new UserFriendlyException(string.Format("提供的注册码无效，请检查！"));
                }
            }
            else   //表示通用注册码
            {
                throw new UserFriendlyException(string.Format("提供的注册码无效，请检查！"));
                //string DecryptCode = DESCryptoService.Decrypt(input.RegCode, MachineCode);   //解密，判断格式是否正确
                //if (DecryptCode == "error") throw new UserFriendlyException(string.Format("注册码无效！"));
                //DateTime RegDate;
                //try
                //{
                //    if (!DateTime.TryParse(DecryptCode, out RegDate))
                //    {
                //        throw new UserFriendlyException(string.Format("注册码无效！"));
                //    }
                //    if (DateTime.Compare(Convert.ToDateTime(DecryptCode), Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"))) < 1)
                //    {
                //        throw new UserFriendlyException(string.Format("注册码无效或已过期！"));
                //    }
                //}
                //catch
                //{
                //    throw new UserFriendlyException(string.Format("提供的注册码无效，请检查！"));
                //}
            }

            //判断是否已经注册
            //注册文件
            string pathRegDate = AppDomain.CurrentDomain.BaseDirectory + @"\Engi.p";  //注册日期
            string lastDate = AppDomain.CurrentDomain.BaseDirectory + @"\RegEnc.dll";       //到期日期
            //string pathfilepath = "Engi.p";
            //string engLstFile = "RegEnc.dll";
            if (!File.Exists(pathRegDate))   //文件不存在，创建文件
            {
                FileStream fs = new FileStream(pathRegDate, FileMode.Create);
                fs.Close();
            }
            if (!File.Exists(lastDate))   //文件不存在，创建文件
            {
                FileStream fs = new FileStream(lastDate, FileMode.Create);
                fs.Close();
            }
            File.WriteAllText(lastDate, input.RegCode);   //注册码写入
            File.WriteAllText(pathRegDate, DESCryptoService.Encrypt(DateTime.Now.ToString("yyyy-MM-dd"), ""));  //注册日期记录
            return true;
        }
        ///<summary>
        /// 服务注册解析
        /// </summary>
        /// <param name="ExpDay">返回剩余天数</param>
        /// <param name="TenantTotal">返回在用租户总数</param>
        /// <param name="FormTotal">返回在用表单总数</param>
        /// <param name="Msg">返回的消息。返回-1:表示注册不通过，>0表示到期天数，>0 msg为空值</param>
        /// <returns>false:表示注册过期或无效，>true:注册表有效</returns>
        public bool ServiceRegAnalysis(out int ExpDay, out int TenantTotal, out int FormTotal, out string Msg)
        {
            Msg = "";
            FormTotal = 0; TenantTotal = 0; ExpDay = 0;
            try
            {
                string pathRegDate = AppDomain.CurrentDomain.BaseDirectory + @"\Engi.p";         //注册日期
                string lastDate = AppDomain.CurrentDomain.BaseDirectory + @"\RegEnc.dll";       //到期日期
                string MachineCode = GetCpuID(); //GetMainHardDiskId();  //获取机器码
                if (!File.Exists(pathRegDate) || !File.Exists(lastDate))   //判断是否缺少系统文件
                {
                    Msg = "请注册，当前机器码[" + MachineCode + "]，请联系管理员！";
                    return false;
                }
                string Engi = File.ReadAllText(pathRegDate);

                DateTime CurrentDate = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"));
                if (!string.IsNullOrEmpty(Engi))
                {
                    Engi = DESCryptoService.Decrypt(Engi, "");
                    if (Engi == "error")
                    {
                        Msg = "注册码无效，当前机器码[" + MachineCode + "]，请联系系统管理员！";
                        return false;
                    }
                    if (!DateTime.TryParse(Engi, out CurrentDate))
                    {
                        Msg = "注册码无效或已经过期，当前机器码[" + MachineCode + "]！";
                        return false;
                    }
                }
                if (DateTime.Compare(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")), CurrentDate) < 0)
                {
                    Msg = "您的系统时间设置错误，当前机器码[" + MachineCode + "]！";
                    return false;
                }
                string RegCode = File.ReadAllText(lastDate);   //获取注册码
                if (string.IsNullOrEmpty(RegCode))
                {
                    Msg = "注册码无效，当前机器码[" + MachineCode + "]，请联系系统管理员！";
                    return false;
                }
                FormTotal = _formRepository.FormsTotal(AbpSession.TenantId);  //获取总数有问题
                if (RegCode.Length > 2 && RegCode.Substring(0, 3) == "AIO")   //AIO注册
                {
                    //解密
                    string DecryptCode = DESCryptoService.Decrypt(RegCode.Substring(3, RegCode.Length - 3), MachineCode);
                    if (DecryptCode == "error")
                    {
                        Msg = "注册码无效，当前机器码[" + MachineCode + "]，请联系系统管理员！";
                        return false;
                    }
                    if (string.IsNullOrEmpty(DecryptCode))
                    {
                        Msg = "注册码无效，当前机器码[" + MachineCode + "]，请联系系统管理员！";
                        return false;
                    }
                    if (DecryptCode.Split('_').Length != 2)
                    {
                        Msg = "注册码无效，当前机器码[" + MachineCode + "]，请联系系统管理员！";
                        return false;
                    }
                    //获取失效日期 ，表单总数
                    DateTime ExpDate; int FormsTotal = 0;
                    if (!DateTime.TryParse(DecryptCode.Split('_')[0].ToString(), out ExpDate) || !int.TryParse(DecryptCode.Split('_')[1].ToString(), out FormsTotal))
                    {
                        Msg = "注册码无效，当前机器码[" + MachineCode + "]，请联系系统管理员！";
                        return false;
                    }
                    TimeSpan sp = ExpDate.Subtract(CurrentDate);
                    if (sp.Days < 1)
                    {
                        Msg = "注册码过期，当前机器码[" + MachineCode + "]，请联系系统管理员！";
                        return false;
                    }
                    if (FormsTotal > 0)
                    {
                        if (FormTotal < 0)
                        {
                            Msg = "获取表单总数异常，当前机器码[" + MachineCode + "]，请联系系统管理员！";
                            return false;
                        }
                        if (FormsTotal < FormTotal)
                        {
                            Msg = "注册使用表单有效数量[" + FormsTotal + "]，已超量，当前机器码[" + MachineCode + "]，请联系系统管理员！";
                            return false;
                        }
                    }
                    ExpDay = sp.Days;
                }
                else   //表示通用注册
                {
                    Msg = "注册码无效，当前机器码[" + MachineCode + "]，请联系系统管理员！";
                    return false;
                    ////解密
                    //string DecryptCode = DESCryptoService.Decrypt(RegCode, MachineCode);
                    //if (DecryptCode == "error")
                    //{
                    //    Msg = "注册码无效，当前机器码[" + MachineCode + "]，请联系系统管理员！";
                    //    return false;
                    //}
                    //if (string.IsNullOrEmpty(DecryptCode))
                    //{
                    //    Msg = "注册码无效，当前机器码[" + MachineCode + "]，请联系系统管理员！";
                    //    return false;
                    //}
                    ////获取失效日期 
                    //DateTime ExpDate;
                    //if (!DateTime.TryParse(DecryptCode, out ExpDate))
                    //{
                    //    Msg = "注册码无效，当前机器码[" + MachineCode + "]，请联系系统管理员！";
                    //    return false;
                    //}
                    //TimeSpan sp = ExpDate.Subtract(CurrentDate);
                    //if (sp.Days < 1)
                    //{
                    //    Msg = "注册码过期，当前机器码[" + MachineCode + "]，请联系系统管理员！";
                    //    return false;
                    //}
                    //ExpDay = sp.Days;
                }
                //TenantTotal = _formRepository.TenantsTotal();
                //if (TenantTotal < 0)
                //{
                //    Msg = "获取已使用租户总数失败，当前机器码[" + MachineCode + "]，请检查！";
                //    return false;
                //}
                //FormTotal = _formRepository.FormsTotal();
                //if (FormTotal < 0)
                //{
                //    Msg = "获取已使用表单总数失败，当前机器码[" + MachineCode + "]，请检查！";
                //    return false;
                //}
                File.WriteAllText(pathRegDate, DESCryptoService.Encrypt(DateTime.Now.ToString("yyyy-MM-dd"), ""));  //记录日期记录
                return true;
            }
            catch(Exception ex)
            {
                Msg = "解析注册异常:"+ex.Message;
                return false;
            }
        }
        /// <summary>
        /// 获取CPU编号
        /// 挚达服务获取报错，The type initializer for 'System.Management.ManagementPath' threw an exception
        /// </summary>
        /// <returns></returns>
        public string GetCpuID()
        {
            string cpuId = null;
            try
            {
                if (OperatingSystem.IsWindows())
                {
                    ManagementPath wmiPath = new ManagementPath(@"\\.\root\cimv2:win32_processor");
                    ManagementClass mClass = new ManagementClass(wmiPath);
                    ManagementObjectCollection moc = mClass.GetInstances();
                    foreach (ManagementObject mo in moc)
                    {
                        var val = mo.Properties["ProcessorId"]?.Value?.ToString();
                        if (!string.IsNullOrEmpty(val)) { cpuId = val; break; }
                    }
                }
                else
                {
                    cpuId = GetFallbackHardwareId();
                }
            }
            catch
            {
                cpuId = GetFallbackHardwareId();
            }
            return string.IsNullOrWhiteSpace(cpuId) ? "error" : cpuId;
        }

        private string GetFallbackHardwareId()
        {
            try
            {
                var interfaces = NetworkInterface.GetAllNetworkInterfaces();
                foreach (var nic in interfaces)
                {
                    if (nic.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                    if (nic.OperationalStatus != OperationalStatus.Up) continue;
                    var mac = nic.GetPhysicalAddress();
                    if (mac != null)
                    {
                        var id = mac.ToString();
                        if (!string.IsNullOrWhiteSpace(id)) return id;
                    }
                }
            }
            catch
            {
            }
            return "error";
        }
        #endregion
    }
}
