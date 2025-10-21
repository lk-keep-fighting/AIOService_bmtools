using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using Abp.Authorization.Roles;
using AIOService.Authorization.Roles;

namespace AIOService.Aio.Dto
{
    public class AppRoleEditDto: EntityDto<int>
    {
        public string AppId { get; set; }

        public List<long> Users  { get; set; }

        public List<int> Roles { get; set; }

    }
}