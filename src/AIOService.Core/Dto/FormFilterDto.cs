using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Dto
{
   public class FormFilterDto
    {
        public string FormId { get; set; }
        public string Filter { get; set; }
        public string TypeId { get; set; }
        public string Type { get; set; }
        public string FieldId { get; set; }
        public string Name { get; set; }
        public string NameSql { get; set; }
        public string DataIndex { get; set; }
        public string RelaTable { get; set; }
        public string RelaType { get; set; }
        public bool  IsReverse { get; set; }
        public string DataType { get; set; }
        public string RelaFieldId { get; set; }
        public long FormVisId { get; set; }
        public long FormDetailId { get; set; }
    }
}
