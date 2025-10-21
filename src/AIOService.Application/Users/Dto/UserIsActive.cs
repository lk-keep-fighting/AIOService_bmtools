using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Users.Dto
{
   public class UserIsActive : EntityDto<long>
    {
        public bool IsActive { get; set; }
    }
}
