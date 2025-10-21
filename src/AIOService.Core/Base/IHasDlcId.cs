using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AIOService.Base
{
    public interface IHasDlcId
    {
        string DlcId { get; set; }
    }
}
