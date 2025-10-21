using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AIOService.Entities;

namespace AIOService.TeamUserss.Dtos
{
    public class CreateOrUpdateTeamUsersInput
{
////BCC/ BEGIN CUSTOM CODE SECTION
////ECC/ END CUSTOM CODE SECTION
        [Required]
        public TeamUsersEditDto TeamUsers { get; set; }

}
}