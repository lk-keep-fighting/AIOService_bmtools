using System;
using Abp.Application.Services.Dto;
using AIOService.Entities;

namespace AIOService.TeamUserss.Dtos
{
    public class TeamUsersListDto : EntityDto
    {
        ////BCC/ BEGIN CUSTOM CODE SECTION
        ////ECC/ END CUSTOM CODE SECTION
        public int TeamId { get; set; }
        public long UId { get; set; }
        public string UserEntityName { get; set; }
        public int? TenantId { get; set; }

    }
}