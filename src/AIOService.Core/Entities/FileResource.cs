using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;


namespace AIOService.Entities
{
    [Table("AioFileResource")]
   public class FileResource: CreationAuditedEntity<string>
    {
        [Key]
        [MaxLength(128)]
        public override string Id { get; set; }

        /// <summary>
        /// 文件名称
        /// </summary>
        [MaxLength(500)]
        public string Name { get; set; }

        /// <summary>
        /// 文件类型
        /// </summary>
        [ForeignKey("TypeTagID")]
        public TypeTag FileType { get; set; }

        /// <summary>
        /// 文件类型
        /// </summary>
        [MaxLength(20)]
        public string TypeTagID { get; set; }

        /// <summary>
        /// 文件存储物理地址
        /// </summary>
        [MaxLength(500)]
        public string FilePath { get; set; }

        /// <summary>
        /// 文件存储请求地址
        /// </summary>
        [MaxLength(500)]
        public string FileUrl { get; set; }
    }


}
