using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Registration
{
    public class ObtainRegCodeDto
    {
        public int FormTotal { get; set; }       //注册表单总数
        public DateTime RegDate { get; set; }    //注册失效日期
        public string MachineCode { get; set; }  //机器码
        public RegType regType { get; set; }     //注册类型，本服务注册，是否本服务注册，是：不需要提供机器码。否：需要提供机器码
    }

    public enum RegType
    {
        m,
        t
    }
}

