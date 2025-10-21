using System.ComponentModel.DataAnnotations;
using AIOService.Entities;

namespace AIOService.TeamUserss.Dtos
{
    public class TeamUsersEditDto
    {
        ////BCC/ BEGIN CUSTOM CODE SECTION
        ////ECC/ END CUSTOM CODE SECTION
        public int? Id { get; set; }
        public int TeamId { get; set; }
        public long UId { get; set; }
        public int? TenantId { get; set; }
    }
}