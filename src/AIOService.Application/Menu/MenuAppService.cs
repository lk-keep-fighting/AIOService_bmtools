using System;
using System.Collections.Generic;
using System.Text;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using System.Linq;
using AIOService.IRepositories;
using Abp.UI;
using AIOService.Entities;
using AIOService.AppStore.Apps;

namespace AIOService.Menu
{
    // [Abp.Authorization.AbpAuthorize]
    public class MenuAppService : AIOServiceAppServiceBase, IMenuAppService
    {
        IRepository<Entities.AioMenu, string> _menuRepo;
        IRepository<Entities.MenuUserRole, long> _menuUserRoleRepo;
        IFormRepository _formRepo;
        IFormUserRoleRepository _teamUsers;
        Authorization.Users.UserManager _userManager;
        string UserId = string.Empty;
        int? TenantId = 0;
        public MenuAppService(IRepository<Entities.AioMenu, string> menuRepo,
        IFormRepository formRepo,
         IFormUserRoleRepository teamUsers,
        IRepository<Entities.MenuUserRole, long> menuUserRoleRepo,
        Authorization.Users.UserManager userManager
        )
        {
            //UserId = "32";
            //TenantId = 3;
            _menuRepo = menuRepo;
            _formRepo = formRepo;
            _teamUsers = teamUsers;
            _menuUserRoleRepo = menuUserRoleRepo;
            _userManager = userManager;
        }
        /// <summary>
        /// 创建菜单，Id为空时默认为GUID
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public AioMenuDto Create(AioMenuDto input)
        {
            if (input == null || string.IsNullOrEmpty(input.Name) || string.IsNullOrEmpty(input.AppId))
            {
                Logger.Error(string.Format("添加失败！参数有误！" + input.ToString()));
                throw new Exception("参数有误");
            }
            var entity = ObjectMapper.Map<AioMenu>(input);
            if (string.IsNullOrEmpty(entity.Id))
                entity.Id = Guid.NewGuid().ToString();
            var rst = _menuRepo.Insert(entity);
            if (rst == null)
            {
                throw new Exception("添加失败");
            }
            return ObjectMapper.Map<AioMenuDto>(rst);
        }

        public void Delete(EntityDto<string> input)
        {
            _menuRepo.Delete(input.Id);
        }
        /// <summary>
        /// 获取单个菜单
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public AioMenuDto Get(EntityDto<string> input)
        {
            //if (AbpSession == null || AbpSession.UserId == null)
            //{
            //    Logger.Warn(string.Format("请先登录！"));
            //}
            //var model = _menuRepo.GetAllIncluding().Where(i => i.Id == input.Id).Where(i => (!string.IsNullOrEmpty(i.VisibleUsers) || !string.IsNullOrEmpty(i.VisibleGroup)))
            var model = _menuRepo.FirstOrDefault(i => i.Id == input.Id);
            if (model == null)
            {
                throw new UserFriendlyException(404, "请求的菜单不存在！");
            }

            return ObjectMapper.Map<AioMenuDto>(model);
        }
        /// <summary>
        /// 获取菜单极其子菜单
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public AioMenuDto GetAndReturnSubMeuns(AioMenuDto input)
        {
            //if (AbpSession == null || AbpSession.UserId == null)
            //{
            //    Logger.Warn(string.Format("请先登录！"));
            //}
            //var model = _menuRepo.GetAllIncluding().Where(i => i.Id == input.Id).Where(i => (!string.IsNullOrEmpty(i.VisibleUsers) || !string.IsNullOrEmpty(i.VisibleGroup)))
            var model = _menuRepo.GetAllIncluding().FirstOrDefault(i => i.Id == input.Id && i.AppId == input.AppId);
            if (model == null)
            {
                Logger.Debug(string.Format("未查询到菜单"));
                return null;
            }
            AioMenuDto menu = ObjectMapper.Map<AioMenuDto>(model);
            menu.SubMenus = QryFormatedMenusList(new QueryMenuInput() { Id = input.Id });   //获取子菜单
            return menu;
        }

        /// <summary>
        /// 获取格式化的菜单，具有上下级关系
        /// </summary>
        /// <param name="input">传模块ModuleId,Id</param>
        /// <returns></returns>
        public List<AioMenuDto> QryFormatedMenusList(QueryMenuInput input)
        {
            List<AioMenuDto> menus = new List<AioMenuDto>();
            var list = _menuRepo.GetAllList(i => i.PId == input.Id);
            if (list == null || list.Count() == 0) return menus;
            var MList = list.OrderBy(i => i.PId);
            if (MList == null || MList.Count() == 0) return menus;
            MList.ToList().ForEach(i =>
            {
                var dto = ObjectMapper.Map<AioMenuDto>(i);
                dto.SubMenus = GetFormatedMenusChildrenList(ObjectMapper.Map<List<Entities.AioMenu>>(list), new QueryMenuInput() { Id = dto.Id });
                menus.Add(dto);
            });
            return menus;
        }
        /// <summary>
        /// 递归，获取子级
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        private List<AioMenuDto> GetFormatedMenusChildrenList(List<Entities.AioMenu> l, QueryMenuInput input)
        {
            List<AioMenuDto> MList = new List<AioMenuDto>();
            var list = l.Where(i => i.PId == input.Id);
            //  .AsEnumerable().Where(i => (!string.IsNullOrEmpty(i.VisibleUsers) && i.VisibleUsers.Split(',').ToList().Contains(UserId))).OrderBy(i => i.ParentId);
            if (list == null || list.Count() == 0) return MList;
            list.ToList().ForEach(i =>
            {
                var dto = ObjectMapper.Map<AioMenuDto>(i);
                dto.SubMenus = GetFormatedMenusChildrenList(l, new QueryMenuInput() { Id = dto.Id });
                MList.Add(dto);
            });
            return MList;
        }
        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public AioMenuDto Update(AioMenuDto input)
        {
            if (input == null || string.IsNullOrEmpty(input.Id))
            {
                Logger.Warn(string.Format("未发现参数值！"));
                throw new Exception("参数有误");
            }
            var list = _menuRepo.FirstOrDefault(i => i.Id == input.Id);
            var rst = _menuRepo.Update(input.Id, i =>
            {
                i.Name = input.Name;
                i.Icon = input.Icon;
                i.OrderNo = input.OrderNo;
                i.ViewId = input.ViewId;
                i.Type = input.Type;
                i.PageId = input.PageId;
                i.PId = input.PId;
                i.Path = input.Path;
                i.Code = input.Code;
                i.Target = input.Target;
                i.TargetContainer = input.TargetContainer;
            });
            if (rst == null)
            {
                throw new Exception("修改失败" + input);
            }
            return ObjectMapper.Map<AioMenuDto>(rst);
        }
        /// <summary>
        /// 模块，菜单分配可见用户组，用户权限。
        /// </summary>
        /// <param name="input">传用户组，用户集合。更新条件Id(支持多个模块，菜单)</param>
        // public void ModifyMenuJurisdictionVisible(MenuJurisdictionInputDto input)
        // {
        //     if (input == null || input.MenuId.Count() <= 0)
        //     {
        //         Logger.Warn("模块，菜单ID为空值，请检查！");
        //     }
        //     var UserId = AbpSession.UserId.ToString();
        //     string JonVisUser = "";
        //     string JonVisGroup = "";
        //     string JonMenuId = "";
        //     if (input.VisibleUsers != null)
        //     {
        //         foreach (var value in input.VisibleUsers)
        //         {
        //             JonVisUser += "" + value + ",";
        //         }
        //         if (!string.IsNullOrEmpty(JonVisUser))
        //         {
        //             JonVisUser = JonVisUser.Substring(0, JonVisUser.Length - 1);
        //         }
        //     }
        //     if (input.VisibleGroup != null)
        //     {
        //         foreach (var value in input.VisibleGroup)
        //         {
        //             JonVisGroup += "" + value + ",";
        //         }
        //         if (!string.IsNullOrEmpty(JonVisGroup))
        //         {
        //             JonVisGroup = JonVisGroup.Substring(0, JonVisGroup.Length - 1);
        //         }
        //     }
        //     if (input.MenuId != null)
        //     {
        //         foreach (var value in input.MenuId)
        //         {
        //             JonMenuId += "" + value + ",";
        //         }
        //         if (!string.IsNullOrEmpty(JonMenuId))
        //         {
        //             JonMenuId = JonMenuId.Substring(0, JonMenuId.Length - 1);
        //         }
        //     }
        //     bool result = _formRepo.ModifyRow("Menus", " VisibleGroup=" + JonVisGroup + @",VisibleUsers=" + JonVisUser + "  ", "Id", JonMenuId, AbpSession.TenantId);
        //     if (!result)
        //     {
        //         Logger.Warn("配置错误！");
        //     }
        // }
        // /// <summary>
        /// 模块，菜单分配可见用户权限。
        /// </summary>
        /// <param name="input">传用户集合。更新条件Id(支持多个模块，菜单)</param>
        // public void ModifyMenuJurisdictionVisibleUser(MenuJurisdictionInputDto input)
        // {
        //     if (input == null || input.MenuId.Count() <= 0)
        //     {
        //         Logger.Warn("模块，菜单ID为空值，请检查！");
        //     }
        //     string JonVisUser = "";
        //     string JonMenuId = "";
        //     if (input.VisibleUsers != null)
        //     {
        //         foreach (var value in input.VisibleUsers)
        //         {
        //             JonVisUser += "" + value + ",";
        //         }
        //         if (!string.IsNullOrEmpty(JonVisUser))
        //         {
        //             JonVisUser = JonVisUser.Substring(0, JonVisUser.Length - 1);
        //         }
        //     }
        //     if (input.MenuId != null)
        //     {
        //         foreach (var value in input.MenuId)
        //         {
        //             JonMenuId += "" + value + ",";
        //         }
        //         if (!string.IsNullOrEmpty(JonMenuId))
        //         {
        //             JonMenuId = JonMenuId.Substring(0, JonMenuId.Length - 1);
        //         }
        //     }
        //     bool result = _formRepo.ModifyRow("Menus", " VisibleUsers=" + JonVisUser + "  ", "Id", JonMenuId, AbpSession.TenantId);
        //     if (!result)
        //     {
        //         Logger.Warn("操作可见权限分配失败！");
        //     }
        // }
        // /// <summary>
        // /// 模块，菜单分配可见用户组权限。
        // /// </summary>
        // /// <param name="input">传用户组集合。更新条件Id(支持多个模块，菜单)</param>
        // public void ModifyMenuJurisdictionVisibleGroup(MenuJurisdictionInputDto input)
        // {
        //     if (input == null || input.MenuId.Count() <= 0)
        //     {
        //         Logger.Warn("模块，菜单ID为空值，请检查！");
        //     }
        //     string JonVisGroup = "";
        //     string JonMenuId = "";
        //     if (input.VisibleGroup != null)
        //     {
        //         foreach (var value in input.VisibleGroup)
        //         {
        //             JonVisGroup += "" + value + ",";
        //         }
        //         if (!string.IsNullOrEmpty(JonVisGroup))
        //         {
        //             JonVisGroup = JonVisGroup.Substring(0, JonVisGroup.Length - 1);
        //         }
        //     }
        //     if (input.MenuId != null)
        //     {
        //         foreach (var value in input.MenuId)
        //         {
        //             JonMenuId += "" + value + ",";
        //         }
        //         if (!string.IsNullOrEmpty(JonMenuId))
        //         {
        //             JonMenuId = JonMenuId.Substring(0, JonMenuId.Length - 1);
        //         }
        //     }
        //     bool result = _formRepo.ModifyRow("Menus", " VisibleGroup=" + JonVisGroup + "  ", "Id", JonMenuId, AbpSession.TenantId);
        //     if (!result)
        //     {
        //         Logger.Warn("操作可见权限分配失败！");
        //     }
        // }
        // /// <summary>
        // /// 模块，菜单分配管理用户组，用户权限
        // /// </summary>
        // /// <param name="input">传管理组，管理用户集合。更新条件Id(支持多个模块，菜单)</param>
        // public void ModifyMenuJurisdictionManagement(MenuJurisdictionInputDto input)
        // {
        //     if (input == null || input.MenuId.Count() <= 0)
        //     {
        //         Logger.Warn("模块，菜单ID为空值，请检查！");
        //     }
        //     var UserId = AbpSession.UserId.ToString();
        //     string JonManUser = "";
        //     string JonManGroup = "";
        //     string JonMenuId = "";
        //     if (input.ManagementUsers != null)
        //     {
        //         foreach (var value in input.ManagementUsers)
        //         {
        //             JonManUser += "" + value + ",";
        //         }
        //         if (!string.IsNullOrEmpty(JonManUser))
        //         {
        //             JonManUser = JonManUser.Substring(0, JonManUser.Length - 1);
        //         }
        //     }
        //     if (input.ManagementGroup != null)
        //     {
        //         foreach (var value in input.ManagementGroup)
        //         {
        //             JonManGroup += "" + value + ",";
        //         }
        //         if (!string.IsNullOrEmpty(JonManGroup))
        //         {
        //             JonManGroup = JonManGroup.Substring(0, JonManGroup.Length - 1);
        //         }
        //     }
        //     if (input.MenuId != null)
        //     {
        //         foreach (var value in input.MenuId)
        //         {
        //             JonMenuId += "" + value + ",";
        //         }
        //         if (!string.IsNullOrEmpty(JonMenuId))
        //         {
        //             JonMenuId = JonMenuId.Substring(0, JonMenuId.Length - 1);
        //         }
        //     }
        //     bool result = _formRepo.ModifyRow("Menus", " ManagementGroup=" + JonManGroup + @",ManagementUsers=" + JonManUser + "  ", "Id", JonMenuId, AbpSession.TenantId);
        //     if (!result)
        //     {
        //         Logger.Warn("操作管理权限分配失败！");
        //     }
        // }
        // /// <summary>
        // /// 模块，菜单分配管理用户组权限
        // /// </summary>
        // /// <param name="input">传管理组集合。更新条件Id(支持多个模块，菜单)</param>
        // public void ModifyMenuJurisdictionManagementGroup(MenuJurisdictionInputDto input)
        // {
        //     if (input == null || input.MenuId.Count() <= 0)
        //     {
        //         Logger.Warn("模块，菜单ID为空值，请检查！");
        //     }
        //     string JonManGroup = "";
        //     string JonMenuId = "";
        //     if (input.ManagementGroup != null)
        //     {
        //         foreach (var value in input.ManagementGroup)
        //         {
        //             JonManGroup += "" + value + ",";
        //         }
        //         if (!string.IsNullOrEmpty(JonManGroup))
        //         {
        //             JonManGroup = JonManGroup.Substring(0, JonManGroup.Length - 1);
        //         }
        //     }
        //     if (input.MenuId != null)
        //     {
        //         foreach (var value in input.MenuId)
        //         {
        //             JonMenuId += "" + value + ",";
        //         }
        //         if (!string.IsNullOrEmpty(JonMenuId))
        //         {
        //             JonMenuId = JonMenuId.Substring(0, JonMenuId.Length - 1);
        //         }
        //     }
        //     bool result = _formRepo.ModifyRow("Menus", " ManagementGroup=" + JonManGroup + @" ", "Id", JonMenuId, AbpSession.TenantId);
        //     if (!result)
        //     {
        //         Logger.Warn("操作管理权限分配失败！");
        //     }
        // }
        // /// <summary>
        // /// 模块，菜单分配管理用户权限
        // /// </summary>
        // /// <param name="input">传管理用户集合。更新条件Id(支持多个模块，菜单)</param>
        // public void ModifyMenuJurisdictionManagementUsers(MenuJurisdictionInputDto input)
        // {
        //     if (input == null || input.MenuId.Count() <= 0)
        //     {
        //         Logger.Warn("模块，菜单ID为空值，请检查！");
        //     }
        //     string JonManUser = "";
        //     string JonMenuId = "";
        //     if (input.ManagementUsers != null)
        //     {
        //         foreach (var value in input.ManagementUsers)
        //         {
        //             JonManUser += "" + value + ",";
        //         }
        //         if (!string.IsNullOrEmpty(JonManUser))
        //         {
        //             JonManUser = JonManUser.Substring(0, JonManUser.Length - 1);
        //         }
        //     }
        //     if (input.MenuId != null)
        //     {
        //         foreach (var value in input.MenuId)
        //         {
        //             JonMenuId += "" + value + ",";
        //         }
        //         if (!string.IsNullOrEmpty(JonMenuId))
        //         {
        //             JonMenuId = JonMenuId.Substring(0, JonMenuId.Length - 1);
        //         }
        //     }
        //     bool result = _formRepo.ModifyRow("Menus", string.Format(" ManagementUsers='{0}'", JonManUser), "Id", JonMenuId, AbpSession.TenantId);
        //     if (!result)
        //     {
        //         Logger.Warn("操作管理权限分配失败！");
        //     }
        // }
        // /// <summary>
        /// 查询按钮查看权限
        /// </summary>
        /// <param name="tableName">表单名</param>
        /// <param name="UserId">操作用户</param>
        /// <param name="UserTeams">用户所在用户权限组</param>
        private void AuthorityMethod(string UserId, string[] UserTeams)
        {
            //if (UserTeams == null)
            //{
            //    UserTeams = new string[0];
            //    //throw new UserFriendlyException(string.Format("您当前无此操作权限！"));
            //}
            var Jurisdiction = _menuRepo.GetAll();//.Where(i => (!string.IsNullOrEmpty(i.VisibleUsers) || !string.IsNullOrEmpty(i.VisibleGroup)))
                                                  // .AsEnumerable().Where(i => (!string.IsNullOrEmpty(i.VisibleUsers) && i.VisibleUsers.Split(',').ToList().Contains(UserId)));
            if (Jurisdiction == null || Jurisdiction.Count() == 0)
            {
                Logger.Warn(string.Format("您当前无此操作权限！"));
            }
        }
        /// <summary>
        /// 绑定页面
        /// </summary>
        /// <param name="menuId"></param>
        /// <param name="pageId"></param>
        public void BindPage(BindPageInput input)
        {
            _menuRepo.Update(input.MenuId, i => i.PageId = input.PageId);
        }
        public PagedResultDto<AioMenuDto> GetAll(QueryMenuInput input)
        {
            return ObjectMapper.Map<PagedResultDto<AioMenuDto>>(_menuRepo.GetAll());
        }

        /// <summary>
        /// 查询是否有操作权限
        /// </summary>
        /// <param name="input">模块，菜单ID</param>
        //public void MenuOperationPermissions(EntityDto<int> input)
        //{
        //    //if (AbpSession == null || AbpSession.UserId == null || AbpSession.UserId == 0)
        //    //{
        //    //    Logger.Warn(string.Format("请先登录！"));
        //    //}
        //    var list = _menuRepo.GetAllIncluding().Where(i => i.Id == input.Id);
        //    if (list == null || list.Count() == 0)
        //    {
        //        Logger.Warn(string.Format("无此信息记录！"));
        //    }
        //    var l = list.AsEnumerable();//.Where(i => (!string.IsNullOrEmpty(i.ManagementUsers) || !string.IsNullOrEmpty(i.ManagementGroup))).Where(i => ((!string.IsNullOrEmpty(i.ManagementGroup)) && (Authorization.Users.UserManager.UserTeams != null) && i.ManagementGroup.Split(',').ToList().Intersect(Authorization.Users.UserManager.UserTeams).Count() > 0) || ((!string.IsNullOrEmpty(i.ManagementUsers)) && i.ManagementUsers.Split(',').ToList().Contains(UserId)));
        //    if (l == null || l.Count() == 0)
        //    {
        //        Logger.Warn(string.Format("您当前无此操作权限！"));
        //    }
        //}

    }

}
