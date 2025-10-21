using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Forms.Dto
{
    public class TemplateFormsUpDto : EntityDto<string>
    {
          public string FormId { get; set; }
          public List<string> FRId { get; set; }   //图片上传表ID
          public string Description { get; set; }   //描述
     }
}
