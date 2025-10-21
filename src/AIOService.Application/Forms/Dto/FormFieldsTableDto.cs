using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Forms.Dto
{
   public class FormFieldsTableDto
    {
        public string FormId { get; set; }      //表单ID
        public List<long> VisibilityId { get; set; }    //用户标签ID
        public bool HideClm { get; set; }    //false:除隐藏列外都获取  true:获取所有列
    }
}
