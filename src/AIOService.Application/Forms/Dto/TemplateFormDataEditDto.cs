using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Forms.Dto
{
   public class TemplateFormDataEditDto
    {
        public JObject jObject { get; set; }
        public SessionUserInputDto sessionUserInputDto { get; set; }
    }
}
