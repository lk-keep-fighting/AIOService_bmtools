using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Dto
{
  public  class UserListDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public string ActiveName { get; set; }
        public string UserName { get; set; }
        public string Surname { get; set; }
    }
}
