using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using AIOService.Entities;

namespace AIOService.Teams.Dtos
{
    public class TeamEditDto : EntityDto
    {
        public string Name { get; set; }
        public long UId { get; set; }
        public int? TenantId { get; set; }
        public string Memo { get; set; }
        public string Code { get; set; }
    }
}