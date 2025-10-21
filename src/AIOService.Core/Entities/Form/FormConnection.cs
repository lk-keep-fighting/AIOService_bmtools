using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;

namespace AIOService.Entities
{
    [Table("AioFormConnection")]
    public class FormConnection: Entity<string>
    {
        public FormConnection()
        {
        }
        [MaxLength(36)]
        public override string Id { get => base.Id; set => base.Id = value; }
        [MaxLength(50)]
        public string Server { get; set; }
        [MaxLength(50)]
        public string Uid { get; set; }
        [MaxLength(50)]
        public string Pwd { get; set; }
        [MaxLength(50)]
        public string DataBase { get; set; }
        [MaxLength(500)]
        public string ConnectionString { get; set; }
        /// <summary>
        /// 数据库类型，1-mysql，2-mssql
        /// </summary>
        public int DbType { get; set; }
    }
}
