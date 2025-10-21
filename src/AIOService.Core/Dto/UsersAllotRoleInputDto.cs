using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Dto
{
    public class UsersAllotRoleInputDto
    {
        public long? UserId { get; set; }
        public string UserName { get; set; }
        public string EmailAddress { get; set; }
        public bool IsTeam { get; set; }
    }
}
