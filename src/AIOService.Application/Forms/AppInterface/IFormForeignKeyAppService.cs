using Abp.Application.Services;
using AIOService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Forms
{
   public interface IFormForeignKeyAppService : IApplicationService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        bool Add(Entities.FormForeignKey input);
        /// <summary>
        /// 更改
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        bool Modify(Entities.FormForeignKey input);
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="Ids"></param>
        /// <returns></returns>
        bool Delete(List<string> Ids);
        /// <summary>
        /// 查找外关联表和字段
        /// </summary>
        /// <param name="ForeignFormId"></param>
        /// <returns></returns>
        List<FormForeignKeyDto> FormForeignKeysList(string ForeignFormId);
        /// <summary>
        /// 查询所有关系
        /// </summary>
        /// <returns></returns>
        List<FormForeignKeyDto> ALLList();
    }
}
