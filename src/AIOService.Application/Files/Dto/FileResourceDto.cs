using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using Abp.Domain.Entities;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AIOService.Files.Dto
{
    [AutoMap(typeof(FileResource))]
    public class FileResourceDto : IEntityDto<string>
    {
        [MaxLength(128)]
        public string Id { get; set; }

        public string Name { get; set; }
        
        public string TypeTagID { get; set; }
       
        public string FilePath { get; set; }

        public string FileUrl { get; set; }

        public long? CreatorUserId { get; set; }
        public DateTime CreationTime { get; set; }

        public long? LastModifierUserId { get; set; }

        public DateTime LastModificationTime { get; set; }
    }
}
