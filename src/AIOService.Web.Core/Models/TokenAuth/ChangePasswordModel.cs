using System.ComponentModel.DataAnnotations;

namespace AIOService.Models.TokenAuth
{
    public class ChangePasswordModel
    {
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
