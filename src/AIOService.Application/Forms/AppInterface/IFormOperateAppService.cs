using Abp.Application.Services;
using Abp.Application.Services.Dto;
using AIOService.Forms.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Forms
{
    public interface IFormOperateAppService : IApplicationService
    {
        /// <summary>
        /// 根据表单ID获取按钮
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        PagedResultDto<FormOperateDto> QryFormOperateALL(FormOperateInputDto input);
        /// <summary>
        /// 根据按钮Id，权限检索表单按钮
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        FormOperateDto QryFormOperateById(EntityDto<int> input);
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="input"></param>
        void Create(FormOperateDto input);
        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="input"></param>
        void Update(FormOperateDto input);
        ///// <summary>
        ///// 单删除FormOperate表单按钮信息（逻辑删除）
        ///// </summary>
        ///// <param name="input">表单按钮编号Id</param>
        //void DeleteFormOperate(EntityDto<string> input);
        /// <summary>
        /// 批量软删除FormField表单字段信息（数据删除）
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        //void BatchDeleteFormOperateBySoft(List<string> input);
        /// <summary>
        /// 根据按钮ID分配用户组，用户权限
        /// </summary>
        /// <param name="input"></param>
        void ModifyButtonJurisdiction(FormOperatesJurisdictionInputDto input);
        /// <summary>
        /// 根据按钮Id，FormId获取用户组，用户权限信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        FormOperatesJurisdictionInputDto QryButtonJurisdiction(FormOperateInputDto input);
    }
}
