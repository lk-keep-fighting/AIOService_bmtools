using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Forms.Dto
{
  public class TemplateFormsInputDto : EntityDto<string>
    {
        public string MenuId { get; set; }    //模块ID
    }
}
