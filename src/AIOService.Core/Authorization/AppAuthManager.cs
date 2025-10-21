using System;
using System.Collections.Generic;
using System.Linq;
using Abp.Domain.Repositories;
using Abp.UI;
using AIOService.AppStore.Apps;
using AIOService.Authorization.Users;
using AIOService.Dto;
using AIOService.Entities;
using AutoMapper;

namespace AIOService.Authorization
{
    public class AppAuthManager
    {
        UserManager _userManager;
        IRepository<Entities.AioMenu, string> _menuRepository;
        IRepository<MenuUserRole, long> _menuUserRoleRepository;
        IRepository<AppUserRole, long> _appUserRoleRepository;

        public AppAuthManager(UserManager userManager,
          IRepository<Entities.AioMenu, string> menuRepository,
            IRepository<MenuUserRole, long> menuUserRoleRepository,
            IRepository<AppUserRole, long> appUserRoleRepository

            )
        {
            _userManager = userManager;
            _menuRepository = menuRepository;
            _menuUserRoleRepository = menuUserRoleRepository;
            _appUserRoleRepository = appUserRoleRepository;
        }



        /// <summary>
        /// 用户获取授权的app
        /// </summary>
        /// <returns></returns>
        public List<AioAppDto> GetAuthorizedApps()
        {
            var authAppUserRole = _appUserRoleRepository.GetAllIncluding(i => i.AppEntity).Where(i => (i.UserId.HasValue ? _userManager.CurUserId == i.UserId.Value : false) || (i.RoleId.HasValue ? _userManager.CurUserRoleIds.Contains(i.RoleId.Value) : false));
            var appList = authAppUserRole.Select(i => i.AppEntity).Distinct();
            return Mapper.Map<List<AioAppDto>>(appList.OrderBy(x => x.OrderNo).OrderBy(x => x.Name));
        }


        /// <summary>
        /// 获取授权的应用菜单
        /// </summary>
        /// <param name="appId">The application identifier.</param>
        /// <returns>List&lt;MenuDto_p4&gt;.</returns>
        public List<AioMenuDto> GetAuthorizedMenusByAppId(string appId)
        {
            var menuIds = _menuUserRoleRepository.GetAll().Where(m => m.AppId == appId && (m.UserId == _userManager.CurUserId || _userManager.CurUserRoleIds.Contains(m.RoleId.HasValue ? m.RoleId.Value : 0))).Select(i => i.MenuId);
            // 用户拥有权限的所有菜单
            List<AioMenu> authrizedMenus = _menuRepository.GetAllIncluding(i => i.FormEntity).Where(i => menuIds.Contains(i.Id)).ToList();
            // 树结构的菜单
            List<AioMenu> treeMenus = authrizedMenus.Where(i => i.PId == "Root").OrderBy(i => i.OrderNo).ToList();
            return GetSubMenus(treeMenus, authrizedMenus);
        }
        /// <summary>
        /// 获取子级菜单
        /// </summary>
        /// <param name="treeMenus">树结构的菜单</param>
        /// <param name="authrizedMenus">所有授权的菜单</param>
        /// <returns></returns>
        private List<AioMenuDto> GetSubMenus(List<Entities.AioMenu> treeMenus, List<AioMenu> authrizedMenus)
        {
            List<AioMenuDto> result = new List<AioMenuDto>();
            foreach (var item in treeMenus)
            {
                AioMenuDto aioMenuDto = AutoMapper.Mapper.Map<AioMenuDto>(item);
                List<Entities.AioMenu> subMenus = authrizedMenus.Where(i => i.PId == item.Id).OrderBy(o => o.OrderNo).ToList();
                aioMenuDto.SubMenus = GetSubMenus(subMenus, authrizedMenus);
                result.Add(aioMenuDto);
            }
            return result;
        }


        /// <summary>
        /// 获取应用的所有菜单用于授权
        /// </summary>
        /// <param name="appId">The application identifier.</param>
        /// <returns>List&lt;MenuDto_p4&gt;.</returns>
        public List<AioMenuDto> GetAllMenusByAppId(string appId)
        {
            var allMenus = _menuRepository.GetAllIncluding(i => i.FormEntity).Where(x => x.AppId == appId).OrderBy(x => x.OrderNo).ToList();
            // 树结构的菜单
            List<AioMenu> treeMenus = allMenus.Where(i => i.PId == "Root").OrderBy(i => i.OrderNo).ToList();
            return GetSubMenus(treeMenus, allMenus);
        }

    }
}
