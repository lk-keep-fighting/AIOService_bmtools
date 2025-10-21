using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Registration
{
   public class MachineCodeDto
    {
        public long? _userId { get; set; }     //当前用户
        public int? _tenantId { get; set; }   //当前租户
        public string _formId { get; set; }  //当前表单
    }

    public class ObRegCodeDto:MachineCodeDto
    {
        public int FormTotal { get; set; }       //注册表单总数
        public DateTime RegDate { get; set; }    //注册失效日期
        public string MachineCode { get; set; }  //机器码
        public RegType regType { get; set; }     //注册类型，本服务注册，是否本服务注册，是：不需要提供机器码。否：需要提供机器码
    }

    public class ServiceCodeDto:MachineCodeDto
    {
        public string RegCode { get; set; }   //注册码
    }
}
