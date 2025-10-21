using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Dto
{
   public class FormForeignKeyDto
    {
        public string ForeignFormId { get; set; }
        public string ForeignFormTableName { get; set;}
        public string ForeignFormName { get; set; }
        public string ForeignFieldId { get; set; }
        public string ForeignFieldDataIndex { get; set; }
        public string ForeignType { get; set; }
        public string ForeignFieldName { get; set; }

        public string FormId { get; set; }
        public string FormTableName { get; set; }
        public string FormName { get; set; }
        public string FieldId { get; set; }
        public string DataIndex { get; set; }
        public string Type { get; set; }
        public string FieldName { get; set; }
    }
}
