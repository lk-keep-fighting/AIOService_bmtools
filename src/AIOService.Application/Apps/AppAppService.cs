using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using AIOService.Aio.Dto;
using AIOService.Dto;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using AIOService.Authorization;
using Microsoft.AspNetCore.Mvc;
using AIOService.AppStore.Apps;

namespace AIOService.Apps
{
    //[AbpAllowAnonymous]
    /// <exclude />
    public class AppAppService : AIOServiceAppServiceBase, IAppAppService
    {
        IRepository<AioApp, string> _appRepository;
        IRepository<Entities.AioMenu, string> _menuRepository;
        IRepository<MenuUserRole, long> _menuUserRoleRepository;
        IRepository<AppUserRole, long> _appUserRoleRepository;
        AppAuthManager _appAuthManager;
        /// <summary>
        /// Initializes a new instance of the <see cref="AioAppAppService" /> class.
        /// </summary>
        /// <param name="appRepository">The application repository.</param>
        public AppAppService(
            IRepository<AioApp, string> appRepository,
            IRepository<Entities.AioMenu, string> menuRepository,
            IRepository<MenuUserRole, long> menuUserRoleRepository,
             IRepository<AppUserRole, long> appUserRoleRepository,
             AppAuthManager appAuthManager
            )
        {
            _appRepository = appRepository;
            _menuRepository = menuRepository;
            _menuUserRoleRepository = menuUserRoleRepository;
            _appUserRoleRepository = appUserRoleRepository;
            _appAuthManager = appAuthManager;
        }


        /// <summary>
        /// 用户获取授权的app
        /// </summary>
        /// <returns></returns>
        public List<AioAppDto> GetMyApps()
        {
            return _appAuthManager.GetAuthorizedApps();
        }



        /// <summary>
        /// 获取授权给当前用户的应用菜单
        /// </summary>
        /// <param name="appId">The application identifier.</param>
        /// <returns>List&lt;MenuDto_p4&gt;.</returns>
        [ApiExplorerSettings(GroupName = "v2")]
        public List<AioMenuDto> GetMyAppMenus(string appId)
        {
            return _appAuthManager.GetAuthorizedMenusByAppId(appId);
        }
        /// <summary>
        /// 获取app所有的菜单用于配置
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        public List<AioMenuDto> GetAppMenus(string appId)
        {
            return ObjectMapper.Map<List<AioMenuDto>>(_appAuthManager.GetAllMenusByAppId(appId));
        }

        /// <summary>
        /// 根据应用编号与角色编号获取已授权给角色的菜单编号列表
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public List<string> GetAppMenuIdsByRoleId(string appId, int roleId)
        {
            var menus = _menuUserRoleRepository.GetAll().Where(i => i.AppId == appId && i.RoleId == roleId).Select(i => i.MenuId);
            return ObjectMapper.Map<List<string>>(menus.ToList());
        }

        public AioAppDto Get(EntityDto<string> input)
        {
            return ObjectMapper.Map<AioAppDto>(_appRepository.Get(input.Id));
        }

        public PagedResultDto<AioAppDto> GetAll(PagedAndSortedResultRequestDto input)
        {
            var l = _appRepository.GetAll().OrderBy(x => x.OrderNo);
            var res = new PagedResultDto<AioAppDto>(l.Count(), ObjectMapper.Map<List<AioAppDto>>(l.Skip(input.SkipCount).Take(input.MaxResultCount).ToList()));
            return res;
        }

        public AioAppDto Create(AioAppDto input)
        {
            return ObjectMapper.Map<AioAppDto>(_appRepository.Insert(ObjectMapper.Map<AioApp>(input)));
        }

        public AioAppDto Update(AioAppDto input)
        {
            return ObjectMapper.Map<AioAppDto>(_appRepository.Update(ObjectMapper.Map<AioApp>(input)));
        }

        public void Delete(EntityDto<string> input)
        {
            _appRepository.Delete(input.Id);
        }

        #region app授权相关

        /// <summary>
        /// 授权菜单可见，以最新的授权为准
        /// </summary>
        public void AuthVisibleMenuUserRole(AuthMenuInput input)
        {
            if (input.Roles != null)
                foreach (var roleId in input.Roles)
                {
                    _menuUserRoleRepository.Delete(i => i.RoleId == roleId && i.AppId == input.AppId && i.Type == 2);
                    foreach (var menuId in input.MenuIds)
                    {
                        _menuUserRoleRepository.Insert(new MenuUserRole()
                        {
                            AppId = input.AppId,
                            MenuId = menuId,
                            RoleId = roleId,
                            Type = 2
                        });
                    }
                }
            if (input.Users != null)
                foreach (var userId in input.Users)
                {
                    _menuUserRoleRepository.Delete(i => i.UserId == userId && i.AppId == input.AppId && i.Type == 2);
                    foreach (var menuId in input.MenuIds)
                    {
                        _menuUserRoleRepository.Insert(new MenuUserRole()
                        {
                            AppId = input.AppId,
                            MenuId = menuId,
                            UserId = userId,
                            Type = 2
                        });
                    }
                }
        }

        /// <summary>
        /// 授权用户和角色
        /// </summary>
        /// <param name="appRoleEditDto"></param>
        public void AuthUserRoles(AppRoleEditDto appRoleEditDto)
        {
            string appId = appRoleEditDto.AppId;
            List<long> users = appRoleEditDto.Users;
            List<int> roles = appRoleEditDto.Roles;
            if (!string.IsNullOrEmpty(appId))
            {
                if (roles != null && roles.Count > 0)
                {
                    roles.ForEach(v =>
                    {
                        var count = _appUserRoleRepository.Count(a => a.RoleId == v && a.AppId == appId);
                        if (count > 0)
                        {
                            throw new Exception("添加失败:RoleId[" + v.ToString() + "],app[" + appId + "]已存在");
                        }
                        else
                        {
                            var appUserRoleEntity = new AppUserRole()
                            {
                                AppId = appId,
                                RoleId = v,
                                Type = 0
                            };
                            var rst = _appUserRoleRepository.Insert(appUserRoleEntity);
                            if (rst == null)
                            {
                                throw new Exception("添加失败");
                            }
                        }
                    });
                }
                if (users != null && users.Count > 0)
                {
                    users.ForEach(v =>
                    {
                        var count = _appUserRoleRepository.Count(a => a.UserId == v && a.AppId == appId);
                        if (count > 0)
                        {
                            throw new Exception("添加失败:UserId[" + v.ToString() + "],app[" + appId + "]已存在");
                        }
                        else
                        {
                            var appUserRoleEntity = new AppUserRole()
                            {
                                AppId = appId,
                                UserId = v,
                                Type = 0
                            };
                            var rst = _appUserRoleRepository.Insert(appUserRoleEntity);
                            if (rst == null)
                            {
                                throw new Exception("添加失败");
                            }
                        }
                    });
                }
            }
            else
            {
                Logger.Error("Appid不能为空");
                throw new Exception("参数有误，Appid不能为空");
            }
        }
        /// <summary>
        /// 批量授权用户和角色
        /// </summary>
        /// <param name="batchAppRoleEditDto"></param>
        public void BatchAuthUserRoles(BatchAppRoleEditDto batchAppRoleEditDto)
        {
            List<string> apps = batchAppRoleEditDto.Apps;
            List<long> users = batchAppRoleEditDto.Users;
            List<int> roles = batchAppRoleEditDto.Roles;
            if (apps != null && apps.Count > 0)
            {
                if (roles != null && roles.Count > 0)
                {
                    roles.ForEach(v =>
                    {
                        apps.ForEach(i =>
                        {
                            var count = _appUserRoleRepository.Count(a => a.RoleId == v && a.AppId == i);
                            if (count > 0)
                            {
                                throw new Exception("添加失败:role[" + v.ToString() + "],app[" + i + "]已存在");
                            }
                            else
                            {
                                var appUserRoleEntity = new AppUserRole()
                                {
                                    AppId = i,
                                    RoleId = v,
                                    Type = 0
                                };
                                var rst = _appUserRoleRepository.Insert(appUserRoleEntity);
                                if (rst == null)
                                {
                                    throw new Exception("添加失败");
                                }
                            }

                        });
                    });
                }
                if (users != null && users.Count > 0)
                {
                    users.ForEach(v =>
                    {
                        apps.ForEach(i =>
                        {
                            var count = _appUserRoleRepository.Count(a => a.UserId == v && a.AppId == i);
                            if (count > 0)
                            {
                                throw new Exception("添加失败:UserId[" + v.ToString() + "],app[" + i + "]已存在");
                            }
                            else
                            {
                                var appUserRoleEntity = new AppUserRole()
                                {
                                    AppId = i,
                                    UserId = v,
                                    Type = 0
                                };
                                var rst = _appUserRoleRepository.Insert(appUserRoleEntity);
                                if (rst == null)
                                {
                                    throw new Exception("添加失败");
                                }
                            }
                        });

                    });
                }
            }
            else
            {
                Logger.Error("apps不能为空");
                throw new Exception("参数有误，apps不能为空");
            }
        }
        /// <summary>
        /// 解除授权
        /// </summary>
        /// <param name="appRoleEditDto"></param>
        public void UnAuthUserRoles(AppRoleEditDto appRoleEditDto)
        {
            string appId = appRoleEditDto.AppId;
            List<long> users = appRoleEditDto.Users;
            List<int> roles = appRoleEditDto.Roles;
            if (!string.IsNullOrEmpty(appId))
            {
                if (roles != null && roles.Count > 0)
                {
                    _appUserRoleRepository.Delete(i => i.AppId == appId && roles.Contains(i.RoleId.Value));
                }
                if (users != null && users.Count > 0)
                {
                    _appUserRoleRepository.Delete(i => i.AppId == appId && users.Contains(i.UserId.Value));
                }
            }
            else
            {
                Logger.Error("Appid不能为空");
                throw new Exception("参数有误，Appid不能为空");
            }
        }
        /// <summary>
        /// 批量解除授权
        /// </summary>
        /// <param name="batchAppRoleEditDto"></param>
        public void BatchUnAuthUserRoles(BatchAppRoleEditDto batchAppRoleEditDto)
        {
            List<string> apps = batchAppRoleEditDto.Apps;
            List<long> users = batchAppRoleEditDto.Users;
            List<int> roles = batchAppRoleEditDto.Roles;
            if (apps != null && apps.Count > 0)
            {
                if (roles != null && roles.Count > 0)
                {
                    _appUserRoleRepository.Delete(i => apps.Contains(i.AppId) && roles.Contains(i.RoleId.Value));
                }
                if (users != null && users.Count > 0)
                {
                    _appUserRoleRepository.Delete(i => apps.Contains(i.AppId) && users.Contains(i.UserId.Value));
                }
            }
            else
            {
                Logger.Error("apps不能为空");
                throw new Exception("参数有误，apps不能为空");
            }
        }
        /// <summary>
        /// 通过roleId获取所有授权的app
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="roleId"></param>
        public List<AioAppDto> GetAuthorizedAppsWithRoleId(string appId, int roleId)
        {
            var listUserRole = _appUserRoleRepository.GetAll().Where(i => i.RoleId == roleId).ToList();
            var listAppid = new List<string>();
            listUserRole.ForEach(v => listAppid.Add(v.AppId));

            if (string.IsNullOrEmpty(appId))
            {
                return ObjectMapper.Map<List<AioAppDto>>(_appRepository.GetAll().Where(i => listAppid.Contains(i.Id)).OrderBy(x => x.OrderNo));
            }
            else
            {
                return ObjectMapper.Map<List<AioAppDto>>(_appRepository.GetAll().Where(i => i.Id == appId && listAppid.Contains(i.Id)).OrderBy(x => x.OrderNo));
            }
        }
        /// <summary>
        /// 通过roleId获取所有未授权授权的app
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="roleId"></param>
        public List<AioAppDto> GetUnAuthorizedAppsWithRoleId(string appId, int roleId)
        {
            var listUserRole = _appUserRoleRepository.GetAll().Where(i => i.RoleId == roleId).ToList();
            var listAppid = new List<string>();
            listUserRole.ForEach(v => listAppid.Add(v.AppId));
            if (string.IsNullOrEmpty(appId))
            {
                return ObjectMapper.Map<List<AioAppDto>>(_appRepository.GetAll().Where(i => !listAppid.Contains(i.Id)).OrderBy(x => x.OrderNo));
            }
            else
            {
                return ObjectMapper.Map<List<AioAppDto>>(_appRepository.GetAll().Where(i => i.Id == appId && !listAppid.Contains(i.Id)).OrderBy(x => x.OrderNo));
            }
        }

        #endregion


        /// <summary>
        /// 用户获取授权的app
        /// </summary>
        /// <returns></returns>
        [Obsolete("作废，使用GetMyApps替换")]
        public List<AioAppDto> GetAuthorizedApps()
        {
            var authAppUserRole = _appUserRoleRepository.GetAllIncluding(i => i.AppEntity).Where(i => (i.UserId.HasValue ? CurUserId == i.UserId.Value : false) || (i.RoleId.HasValue ? CurUserRoleIds.Contains(i.RoleId.Value) : false));
            var appList = authAppUserRole.Select(i => i.AppEntity).Distinct();
            return ObjectMapper.Map<List<AioAppDto>>(appList.OrderBy(x => x.OrderNo));
        }
    }
}

