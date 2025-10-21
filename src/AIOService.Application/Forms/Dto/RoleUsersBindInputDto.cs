using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Forms.Dto
{
   public class RoleUsersBindInputDto
    {
        public int RoleId { get; set; }
        public List<long> UserList { get; set; }
    }
}
