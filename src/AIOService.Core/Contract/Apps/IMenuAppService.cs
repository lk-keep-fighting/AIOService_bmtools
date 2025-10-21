using Abp.Application.Services;
using Abp.Application.Services.Dto;
using AIOService.AppStore.Apps;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.AppStore.Apps
{
    public interface IMenuAppService : IApplicationService, ICrudAppService<AioMenuDto, string, QueryMenuInput>
    {

        /// <summary>
        /// 获取格式化的菜单，具有上下级关系
        /// </summary>
        /// <param name="input">传模块ModuleId,Id</param>
        /// <returns></returns>
        List<AioMenuDto> QryFormatedMenusList(QueryMenuInput input);
        /// <summary>
        /// 模块，菜单分配可见用户组，用户权限。
        /// </summary>
        /// <param name="input">传用户组，用户集合。更新条件Id(支持多个模块，菜单)</param>
        // void ModifyMenuJurisdictionVisible(MenuJurisdictionInputDto input);
        // /// <summary>
        // /// 模块，菜单分配可见用户权限。
        // /// </summary>
        // /// <param name="input">传用户集合。更新条件Id(支持多个模块，菜单)</param>
        // void ModifyMenuJurisdictionVisibleUser(MenuJurisdictionInputDto input);
        // /// <summary>
        // /// 模块，菜单分配可见用户组权限。
        // /// </summary>
        // /// <param name="input">传用户组集合。更新条件Id(支持多个模块，菜单)</param>
        // void ModifyMenuJurisdictionVisibleGroup(MenuJurisdictionInputDto input);
        // /// <summary>
        // /// 模块，菜单分配管理用户组，用户权限
        // /// </summary>
        // /// <param name="input">传管理组，管理用户集合。更新条件Id(支持多个模块，菜单)</param>
        // void ModifyMenuJurisdictionManagement(MenuJurisdictionInputDto input);
        /// <summary>
        /// 模块，菜单分配管理用户组权限
        /// </summary>
        /// <param name="input">传管理组集合。更新条件Id(支持多个模块，菜单)</param>
        // void ModifyMenuJurisdictionManagementGroup(MenuJurisdictionInputDto input);
        // /// <summary>
        // /// 模块，菜单分配管理用户权限
        // /// </summary>
        // /// <param name="input">传管理用户集合。更新条件Id(支持多个模块，菜单)</param>
        // void ModifyMenuJurisdictionManagementUsers(MenuJurisdictionInputDto input);
        /// <summary>
        /// 查询是否有操作权限
        /// </summary>
        /// <param name="input">模块，菜单ID</param>
        //  void MenuOperationPermissions(EntityDto<int> input);
        
        /// <summary>
        /// 绑定页面
        /// </summary>
        /// <param name="input"></param>
        void BindPage(BindPageInput input);
    }
}