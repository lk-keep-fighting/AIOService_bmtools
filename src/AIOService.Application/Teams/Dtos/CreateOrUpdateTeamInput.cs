using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AIOService.Entities;

namespace AIOService.Teams.Dtos
{
    public class CreateOrUpdateTeamInput
{
////BCC/ BEGIN CUSTOM CODE SECTION
////ECC/ END CUSTOM CODE SECTION
        [Required]
        public TeamEditDto Team { get; set; }

}
}