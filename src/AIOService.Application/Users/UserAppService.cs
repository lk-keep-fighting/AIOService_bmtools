using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using AIOService.Authorization;
using AIOService.Authorization.Users;
using AIOService.Users.Dto;
using Microsoft.AspNetCore.Identity;
using AIOService.Entities;
using System;
using Abp.UI;
using AIOService.Dto;
using System.Linq;
using AIOService.MultiTenancy;
using AIOService.IRepositories;
using AIOService.Authorization.Roles;
using Abp.Organizations;

namespace AIOService.Users
{
    /* THIS IS JUST A SAMPLE. */
    [AbpAuthorize]
    public class UserAppService : AIOServiceAppServiceBase, IUserAppService
    {
        private readonly IRepository<User, long> _userRepository;
        IRepository<Role> _roleRepo;
        IRepository<OrganizationUnit, long> _orgRepo;
        //private readonly IRepository<R_Executor_User> _r_Executor_UserRepository;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IRepository<Tenant> _tenantRepository;


        IDbHelperRepository _dbHelper;
        ISelectRepository _selectRepository;
        IFormDataRepository _formDataRepository;
        public UserAppService(
            IRepository<User, long> userRepository,
            IRepository<Role> roleRepo,
            IRepository<OrganizationUnit, long> orgRepo,
            IRepository<Tenant> tenantRepository,
            //IRepository<R_Executor_User> r_Executor_UserRepository,
            IPasswordHasher<User> passwordHasher,
            IDbHelperRepository dbHelper,
            ISelectRepository selectRepository,
            IFormDataRepository formDataRepository
            )
        {
            _userRepository = userRepository;
            _roleRepo = roleRepo;
            _orgRepo = orgRepo;
            //_r_Executor_UserRepository = r_Executor_UserRepository;
            _passwordHasher = passwordHasher;
            _dbHelper = dbHelper;
            _selectRepository = selectRepository;
            _formDataRepository = formDataRepository;
            _tenantRepository = tenantRepository;
        }
        [Obsolete("未使用")]
        public async Task ProhibitPermission(ProhibitPermissionInput input)
        {

            //var user = await UserManager.GetUserByIdAsync(input.UserId);
            //var permission = PermissionManager.GetPermission(input.PermissionName);

            //await UserManager.ProhibitPermissionAsync(user, permission);
        }
        [Obsolete("未使用")]
        //Example for primitive method parameters.
        public async Task RemoveFromRole(long userId, string roleName)
        {
            var user = await UserManager.FindByIdAsync(userId.ToString());
            CheckErrors(await UserManager.RemoveFromRoleAsync(user, roleName));
        }
        /// <summary>
        /// 获取用户列表
        /// </summary>
        /// <returns></returns>
        public async Task<ListResultDto<UserDto>> GetUsers()
        {
            var users = _userRepository.GetAllIncluding(i => i.Roles, i => i.UserOrganizationUnits).ToList();

            return new ListResultDto<UserDto>(
                ObjectMapper.Map<List<UserDto>>(users)
                );
        }
        //[Obsolete("未使用")]
        //public List<long> GetExecUserIdList(string execId)
        //{
        //    List<long> list = new List<long>();
        //    _r_Executor_UserRepository.GetAllList(e => e.ExecId == execId).ForEach(i => list.Add(i.UserId));
        //    return list;
        //}
        /// <summary>
        /// 1
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public UserDto Get(EntityDto<long> input)
        {
            var user = _userRepository.FirstOrDefault(input.Id);
            if (user == null)
            {
                throw new UserFriendlyException("此用户信息不存在！");
            }
            return ObjectMapper.Map<UserDto>(user);
        }
        /// <summary>
        /// 1
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public PagedResultDto<UserDto> GetAll(QueryInput input)
        {
            //input.InputStr = input.InputStr ?? "";
            var query = _userRepository.GetAllIncluding(i => i.Roles, i => i.UserOrganizationUnits);
            if (!string.IsNullOrWhiteSpace(input.InputStr))
                query = query.Where(i => i.Name.Contains(input.InputStr));
            var userList = query.ToList();
            List<UserDto> userDtos = new List<UserDto>();
            foreach (var item in userList)
            {
                var dto = ObjectMapper.Map<UserDto>(item);
                var roleIds = item.Roles.Select(i => i.RoleId).ToList();
                // 循环引用出错 估注释
                //dto.RoleList = _roleRepo.GetAllList(i => roleIds.Contains(i.Id));
                var orgIds = item.UserOrganizationUnits.Select(i => i.OrganizationUnitId).ToList();
                dto.OrganizationUnitList = _orgRepo.GetAllList(i => orgIds.Contains(i.Id));
                userDtos.Add(dto);
            }
            return new PagedResultDto<UserDto>(userDtos.Count, userDtos);
        }
        /// <summary>
        /// 1
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public UserDto Create(CreateUserInput input)
        {
            var existUser = _userRepository.FirstOrDefault(i => i.UserName == input.UserName && i.TenantId == AbpSession.TenantId);
            if (existUser != null)
            {
                throw new UserFriendlyException((int)CoreHttpStatusCode.Error, string.Format("此{0}已存在！", input.UserName));
            }
            try
            {
                var user = ObjectMapper.Map<User>(input);
                user.TenantId = AbpSession.TenantId;
                user.Password = _passwordHasher.HashPassword(user, input.Password);
                user.IsEmailConfirmed = true;
                if (string.IsNullOrEmpty(user.EmailAddress))
                {
                    user.EmailAddress = user.UserName + "@aio.com";
                }
                user.NormalizedEmailAddress = user.EmailAddress.ToUpper();
                user.NormalizedUserName = user.UserName.ToUpper();
                user.IsActive = true;
                user.IsDeleted = false;
                user = _userRepository.Insert(user);
                //if (string.IsNullOrEmpty(input.ExecId))
                //{
                //    _r_Executor_UserRepository.Insert(new R_Executor_User() { ExecId = input.ExecId, UserId = user.Id });
                //}
                return ObjectMapper.Map<UserDto>(user);
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException((int)CoreHttpStatusCode.Error, ex.ToString());
            }
            //CheckErrors(await UserManager.CreateAsync(user));
        }
        /// <summary>
        /// 1
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool Update(CreateUserInput input)
        {
            // 判获得当前登陆用户信息
            var u = _userRepository.FirstOrDefault(i => i.Id == AbpSession.UserId);
            // 当前登陆用户可以修改自己,admin可以修改所有
            if (u != null && u.Id > 0 && u.UserName != "admin")
            {
                if (u.IsDeleted)
                {
                    throw new UserFriendlyException("此用户已被注销！");
                }
                if (AbpSession.UserId != input.Id)
                {
                    throw new UserFriendlyException("不允许修改其他用户信息！");
                }
            }
            //else
            //{   //当前登陆用户可以修改自己,admin可以修改所有
            //    if (u != null && u.Name != null && !u.UserName.Equals(input.UserName))
            //    {
            //        throw new UserFriendlyException("不允许修改[admin]登录账户！");
            //    }
            //    else
            //        throw new UserFriendlyException("不存在此用户信息！");
            //}
            var existUser = _userRepository.FirstOrDefault(i => i.UserName == input.UserName && i.Id != input.Id && i.TenantId == AbpSession.TenantId);
            if (existUser != null && existUser.Id > 0)
            {
                throw new UserFriendlyException((int)CoreHttpStatusCode.Error, string.Format("此{0}已存在！", input.UserName));
            }
            try
            {
                var user = ObjectMapper.Map<User>(input);

                user.TenantId = AbpSession.TenantId;
                user.Password = _passwordHasher.HashPassword(user, input.Password);
                user.IsEmailConfirmed = true;
                user.EmailAddress = user.UserName + "@aio.com";
                //if (string.IsNullOrEmpty(user.EmailAddress))
                //{
                //    user.EmailAddress = user.UserName + "@aio.com";
                //}
                user.NormalizedEmailAddress = user.EmailAddress.ToUpper();
                user.NormalizedUserName = user.UserName.ToUpper();
                return _selectRepository.UpdateUser(new AIOService.Dto.EditUserInputDto()
                {
                    Id = user.Id,
                    Name = user.Name,
                    EmailAddress = user.EmailAddress,
                    NormalizedEmailAddress = user.NormalizedEmailAddress,
                    Password = user.Password,
                    Surname = user.Surname,
                    UserId = AbpSession.UserId,
                    UserName = user.UserName
                }, AbpSession.TenantId);
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        /// <summary>
        /// 1
        /// </summary>
        /// <param name="input"></param>
        public void Delete(EntityDto<long> input)
        {
            _userRepository.Delete(input.Id);
        }

        public async Task CreateUser(CreateUserInput input)
        {
            var existUser = _userRepository.FirstOrDefault(i => i.UserName == input.UserName);
            if (existUser != null)
            {
                throw new UserFriendlyException((int)CoreHttpStatusCode.Error, string.Format("此{0}已存在！", input.UserName));
            }
            try
            {
                var user = ObjectMapper.Map<User>(input);

                user.TenantId = AbpSession.TenantId;
                user.Password = _passwordHasher.HashPassword(user, input.Password);
                user.IsEmailConfirmed = true;

                if (string.IsNullOrEmpty(user.EmailAddress))
                {
                    user.EmailAddress = user.UserName + "@aio.com";
                }
                user.NormalizedEmailAddress = user.EmailAddress.ToUpper();
                user.NormalizedUserName = user.UserName.ToUpper();

                var id = await _userRepository.InsertAndGetIdAsync(user);
                //if (string.IsNullOrEmpty(input.ExecId))
                //{
                //    await _r_Executor_UserRepository.InsertAsync(new R_Executor_User() { ExecId = input.ExecId, UserId = id });
                //}
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException((int)CoreHttpStatusCode.Error, ex.ToString());
            }
            //CheckErrors(await UserManager.CreateAsync(user));
        }
        [Obsolete("未使用")]
        public User GetUserModel(long id)
        {
            return _userRepository.Get(id);
        }
        [Obsolete("未使用")]
        /// <summary>
        /// 鏍规嵁鐢ㄦ埛鐧诲綍鍚嶈幏鍙栧叧鑱旂?鎴?
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public List<int> GetRelaTenantsByUserName(string userName)
        {
            var list = _userRepository.GetAllList(i => i.UserName == userName).ToList();
            var tenantList = new List<int>();
            list.ForEach(i =>
            {
                if (i.TenantId.HasValue)
                {
                    tenantList.Add(i.TenantId.Value);
                }
            });
            return tenantList;
        }
        [Obsolete("未使用")]
        /// <summary>
        /// 鑾峰彇绉熸埛淇℃伅
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public int? GetTenantIdByUserName(string userName)
        {
            var tId = _dbHelper.JGetSingle("select top 1 tenantId from abpusers where username='" + userName + "'  and TenantId is not null order by id ");
            //var tId = _dbHelper.JGetSingle("select top 1 tenantId from abpusers where username='" + userName + "'  and TenantId ='9' order by tenantId ");
            if (tId == null || string.IsNullOrEmpty(tId.ToString()))
            {
                return null;
            }
            else
            {
                return int.Parse(tId.ToString());
            }
        }
        /// <summary>
        /// 启用/禁用用户   1
        /// </summary>
        /// <param name="Id">用户Id</param>
        /// <param name="IsActive">true:启用 false:禁用</param>
        /// <param name="IsActive">true:启用 false:禁用</param>
        /// <returns></returns>
        public bool ModifyUserIsActive(UserIsActive input)
        {
            if (AbpSession.UserId == input.Id && !input.IsActive)
            {
                throw new UserFriendlyException((int)CoreHttpStatusCode.Error, string.Format("不允许对当前登录用户设置禁用！"));
            }
            var u = _userRepository.GetAll().Where(i => i.Id == input.Id);
            if (u == null || u.ToList().Count == 0) throw new UserFriendlyException((int)CoreHttpStatusCode.Error, string.Format("不存在此用户记录，请重新刷新数据！"));
            if (input.IsActive)
            {
                if (u.ToList()[0].IsActive == true)
                    throw new UserFriendlyException((int)CoreHttpStatusCode.Error, string.Format("[" + u.ToList()[0].Name + "]已启用，无需重复操作！"));
            }
            else
            {
                if (u.ToList()[0].IsActive == false)
                    throw new UserFriendlyException((int)CoreHttpStatusCode.Error, string.Format("[" + u.ToList()[0].Name + "]已被禁用，无需重复操作！"));
            }
            u.ToList()[0].IsActive = input.IsActive;
            return _formDataRepository.ModifyUserIsActive(u.ToList()[0]);
        }
        /// <summary>
        /// 更改租户名称和图标
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool ModifyTenant(TenantDto input)
        {
            if (AbpSession.TenantId == null) throw new UserFriendlyException((int)CoreHttpStatusCode.Error, string.Format("请先登录！"));
            // if (input==null || input.Id==0) throw new UserFriendlyException((int)CoreHttpStatusCode.Error, string.Format("请传参！"));
            input.Id = AbpSession.TenantId ?? 0;
            //if (AbpSession.TenantId!=input.Id) throw new UserFriendlyException((int)CoreHttpStatusCode.Error, string.Format("更改的租户和当前登录租户不一致！"));
            var t = _tenantRepository.Update(input.Id, i =>
              {
                  i.Name = input.Name;
                  i.IconFile = input.IconFile;

              });
            if (t != null && t.Id > 0) return true;
            else return false;
        }
        /// <summary>
        /// 根据当前登录用户获取租户信息
        /// </summary>
        /// <returns></returns>
        public Tenant TenantEntity()
        {
            if (AbpSession.TenantId == null) throw new UserFriendlyException((int)CoreHttpStatusCode.Error, string.Format("请先登录！"));
            var ten = _tenantRepository.FirstOrDefault(i => i.Id == AbpSession.TenantId);
            if (ten == null) throw new UserFriendlyException((int)CoreHttpStatusCode.Error, string.Format("未检测到当前登录租户信息！"));
            return ten;
        }
        /// <summary>
        /// 根据租户Id获取信息
        /// </summary>
        /// <param name="tenantId">租户Id</param>
        /// <returns></returns>
        public Tenant TenantById(int? tenantId)
        {
            var tenant = _tenantRepository.FirstOrDefault(i => i.Id == tenantId);
            return tenant;
        }
    }
}