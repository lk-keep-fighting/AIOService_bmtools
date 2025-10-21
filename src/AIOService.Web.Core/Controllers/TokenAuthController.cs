using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Abp.Authorization;
using Abp.Authorization.Users;
using Abp.MultiTenancy;
using Abp.Runtime.Security;
using Abp.UI;
using AIOService.Authentication.External;
using AIOService.Authentication.JwtBearer;
using AIOService.Authorization;
using AIOService.Authorization.Users;
using AIOService.Models.TokenAuth;
using AIOService.MultiTenancy;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Abp.Domain.Repositories;
using AIOService.Users;
using AIOService.Entities;
using AIOService.IRepositories;
using Abp.Runtime.Session;
using Abp.Application.Services;
using AIOService.Extensions;
using AIOService.Registration;
using AIOService.EntityFrameworkCore.Seed;
using AIOService.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AIOService.Configuration;
using AIOService.Web;
using AIOService.DataQuery;
using JWT.Serializers;
using JWT;
using JWT.Algorithms;
using Newtonsoft.Json.Linq;

namespace AIOService.Controllers
{
    [Route("api/[controller]/[action]")]
    public class TokenAuthController : AIOServiceControllerBase
    {

        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IRepository<User, long> _userRepository;
        private readonly LogInManager _logInManager;
        private readonly ITenantCache _tenantCache;
        private readonly AbpLoginResultTypeHelper _abpLoginResultTypeHelper;
        private readonly TokenAuthConfiguration _configuration;
        private readonly IExternalAuthConfiguration _externalAuthConfiguration;
        private readonly IExternalAuthManager _externalAuthManager;
        private readonly UserRegistrationManager _userRegistrationManager;
        private readonly IServiceRegAppService _serviceRegApp;
        // private readonly IShareAppService _shareApp;
        private readonly IFormForeignKeyRepository _foreignKeyRepository;
        private readonly IRepository<Company, string> _companyRepository;
        AIOService.Forms.IFormForeignKeyAppService _formForeignKeyApp;
        IFormRepository _formRepository;
        IFormFieldRepository _formFieldRepository;
        Abp.Configuration.Startup.IAbpStartupConfiguration _abpconfiguration;
        private TenantCacheItem _curTenant;
        IUserAppService _userApp;
        TenantManager _tenantManager;
        private readonly AbpZeroDbMigrator _migrator;
        private readonly IFormDataRepository _formData;

        public TokenAuthController(
            IPasswordHasher<User> passwordHasher,
            IRepository<User, long> userRepository,
            LogInManager logInManager,
            ITenantCache tenantCache,
            AbpLoginResultTypeHelper abpLoginResultTypeHelper,
            TokenAuthConfiguration configuration,
            IExternalAuthConfiguration externalAuthConfiguration,
            IExternalAuthManager externalAuthManager,
            UserRegistrationManager userRegistrationManager,
            IUserAppService userApp,
            TenantManager tenantManager,
            IServiceRegAppService serviceRegApp,
            IFormRepository formRepository,
            IFormFieldRepository formFieldRepository,
            AbpZeroDbMigrator migrator,
            Abp.Configuration.Startup.IAbpStartupConfiguration abpconfiguration,
            IFormDataRepository formData,
            // IShareAppService shareAppService,
            IFormForeignKeyRepository foreignKeyRepository,
            IRepository<Company, string> companyRepository,
            AIOService.Forms.IFormForeignKeyAppService formForeignKeyApp
            // UserManager userManager
            )
        {
            _passwordHasher = passwordHasher;
            _userRepository = userRepository;
            _logInManager = logInManager;
            _tenantCache = tenantCache;
            _abpLoginResultTypeHelper = abpLoginResultTypeHelper;
            _configuration = configuration;
            _externalAuthConfiguration = externalAuthConfiguration;
            _externalAuthManager = externalAuthManager;
            _userRegistrationManager = userRegistrationManager;
            _userApp = userApp;
            _tenantManager = tenantManager;
            _serviceRegApp = serviceRegApp;
            _formRepository = formRepository;
            _formFieldRepository = formFieldRepository;
            _migrator = migrator;
            _abpconfiguration = abpconfiguration;
            _formData = formData;
            // _shareApp = shareAppService;
            _foreignKeyRepository = foreignKeyRepository;
            _companyRepository = companyRepository;
            _formForeignKeyApp = formForeignKeyApp;
            // _userManager = userManager;
        }
        //登录
        [HttpPost]
        public async Task<AuthenticateResultModel> Authenticate([FromBody] AuthenticateModel model)
        {
            string Msg = "";
            int expDay = 0, formsTotal = 0, tenantTotal = 0;
            //解析注册
            //if (!_serviceRegApp.ServiceRegAnalysis(out expDay, out tenantTotal, out formsTotal, out Msg))   //返回当前正使用的表单总数和租户总数
            //{
            //    return new AuthenticateResultModel()
            //    {
            //        IsReg = false,    //注册解析失败
            //        MachinCode = _serviceRegApp.GetMainHardDiskId(),   //机器码
            //        RegMsg = Msg      //注册解析异常消息
            //    };
            //}
            try
            {
                string host = HttpContext.Request.Host.Host;
                //host = "fwfch.aio315.com";
                //if (AIOServiceConsts.ConnString.Count == 0)
                //{
                //host = "gyls.aio315.com";
                //}
                string tenancyName = string.IsNullOrEmpty(model.TenancyName) ? host.Split('.')[0] : model.TenancyName;
                Logger.Info(host);
                int? tenantid = 0;
                string IconFile = "";
                var tenancy = _tenantManager.FindByTenancyName(tenancyName);
                //多租户，多数据库。域名地址不正确，则提示,(现将域名不正确不允许登录注释掉，因为有本地IP，外网IP网址登录的情况，导致不可登录，导致更新服务，平台失败)
                if (tenancy == null)
                {
                    throw new UserFriendlyException((int)CoreHttpStatusCode.校验失败, "无此租户信息，请检查！", "");
                    // tenantid = _userApp.GetTenantIdByUserName(model.UserNameOrEmailAddress);
                    // var t = _userApp.TenantById(tenantid);
                    // if (t != null) IconFile = t.IconFile;
                    // AbpSession.Use(tenantid, null);
                    // var ConnStr = !string.IsNullOrEmpty(t.ConnectionString) ? SimpleStringCipher.Instance.Decrypt(t.ConnectionString) : AIOServiceConsts.ConnectionString;
                    // //判断数据库是否在集合中，是否是默认数据库。防止租户已注册，但对应的数据库不存在或连接已删除，则不允许登录
                    // if (!AIOServiceConsts.ConnString.ContainsValue(ConnStr) && !ConnStr.Equals(AIOServiceConsts.ConnectionString))
                    // {
                    //     //检查数据库连接是否成功
                    //     if (!_formRepository.CheckDataBaseConnString(ConnStr))
                    //     {
                    //         throw new UserFriendlyException((int)CoreHttpStatusCode.校验失败, " 此租户数据库连接失败，请检查！", "");
                    //     }
                    // }
                    // AIOServiceConsts.CacheConnString(t.Id.ToString(), ConnStr);
                    // _migrator.CreateOrMigrateForTenant(t);
                }
                else
                {
                    /*
                     * 一个宿主多租户多数据库，(appsetting.json)配置主数据库链接。注册租户，sql链接字符串为空则使用宿主数据库，有配置
                     * 数据库链接地址，则系统自动建立一个新的数据库，同时在宿主数据库租户表添加此租户信息，新租户数据库用户表添加默认(admin)用户信息,
                     * 租户和用户权限信息，租户信息不添加，但添加的默认用户的租户id对应宿主租户表中
                     */
                    if (!string.IsNullOrEmpty(tenancy.ConnectionString))
                    {
                        var ConnStr = SimpleStringCipher.Instance.Decrypt(tenancy.ConnectionString);
                        //判断数据库是否在集合中，是否默认数据库。防止租户已注册，但对应的数据库不存在或连接已删除，则不允许登录
                        if (!AIOServiceConsts.ConnStrings.ContainsValue(ConnStr) && !ConnStr.Equals(AIOServiceConsts.ConnectionString))
                        {
                            //检查数据库连接是否成功
                            if (!_formRepository.CheckDataBaseConnString(ConnStr))
                            {
                                throw new UserFriendlyException((int)CoreHttpStatusCode.校验失败, " 此租户数据库连接失败，请检查！", "");
                            }
                        }
                        AIOServiceConsts.CacheConnString(tenancy.Id.ToString(), ConnStr);
                        //_migrator.CreateOrMigrateForTenant(tenancy);
                    }
                    else
                    {
                        AIOServiceConsts.CacheConnString(tenancy.Id.ToString(), AIOServiceConsts.ConnectionString);
                        //_migrator.CreateOrMigrateForTenant(tenancy);
                    }
                    tenantid = tenancy.Id;
                    IconFile = tenancy.IconFile;
                    AbpSession.Use(tenancy.Id, null);
                }
                //    _operLogRepo.Create(new OperLog()
                //    {
                //        Id = Guid.NewGuid().ToString(),
                //        FormId = "1232323",
                //        TenantId = tenantid ?? 0,
                //        Uid = AbpSession.UserId ?? 0,
                //        Describe = DateTime.Now + "时间段,登录获取的域名:" + host 
                //});
                var loginResult = await GetLoginResultAsync(
                     model.UserNameOrEmailAddress,
                     model.Password,
                     GetTenancyNameOrNull()
                 );

                //if (loginResult.User.IsDeleted)
                //{
                //    throw new UserFriendlyException((int)CoreHttpStatusCode.校验失败, " 此用户已被注销！", "");
                //}
                //if (loginResult.User.IsActive)
                //{
                //    throw new UserFriendlyException((int)CoreHttpStatusCode.校验失败, "此用户已被禁用！", "");
                //}
                // var list = _teamUsersRepo.GetALLByTeamUsers(AbpSession.TenantId, loginResult.User.Id);
                string TeamStr = tenancyName;
                //UserManager.UserTeams = new string[0];

                var accessToken = CreateAccessToken(CreateJwtClaims(loginResult.Identity, TeamStr), loginResult.User);
                return new AuthenticateResultModel
                {
                    AccessToken = accessToken,
                    EncryptedAccessToken = GetEncrpyedAccessToken(accessToken),
                    ExpireInSeconds = (int)_configuration.Expiration.TotalSeconds,
                    TenantDisplayName = _curTenant?.Name,
                    IconFile = IconFile,
                    ExpDay = expDay,
                    UserId = loginResult.User.Id,
                    FormsTotal = formsTotal,
                    TenantTotal = tenantTotal,
                    // Companys = AutoMapper.Mapper.Map<List<CompanyDto>>(loginResult.User.AllCompanys),
                    LoginInCompany = AutoMapper.Mapper.Map<CompanyDto>(loginResult.User.LoginInCompanyEntity),
                    IsReg = true    //注册成功
                };
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException((int)CoreHttpStatusCode.校验失败, (ex.Message ?? "") == "" ? "登录失败" : ex.Message);//"登陆失败",
            }
        }


        [HttpPost]
        /// <summary>
        /// 通过相同密钥的token登录，会解析token内容，
        /// user_name对应user表中webUserId，
        /// 用户内部系统方便互认
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<AuthenticateResultModel> Authenticate2([FromBody] AuthenticateModel2 model)
        {
            string Msg = "";
            //JSON序列化与反序列化的接口
            IJsonSerializer serializer = new JsonNetSerializer();
            //UTC日期时间的提供程序。
            var provider = new UtcDateTimeProvider();
            //给定JWT，在不引发异常的情况下验证其签名的正确性
            IJwtValidator validator = new JwtValidator(serializer, provider);
            //Base64编码器
            IBase64UrlEncoder urlEncoder = new JwtBase64UrlEncoder();
            //对称 JWT签名的算法
            IJwtAlgorithm algorithm = new HMACSHA256Algorithm();
            //JWT解码器
            IJwtDecoder decoder = new JwtDecoder(serializer, validator, urlEncoder, algorithm);

            try
            {
                //解析后的json
                //token 要解析的token
                //secret 解析token需要的秘钥
                //verify 是否验证签名（默认为true）
                var json = decoder.Decode(model.WebUserToken, _configuration.SecurityKey.Key, verify: true);

                var jObj = JObject.Parse(json);
                var webUserId = jObj["user_name"].ToString();
                int expDay = 0, formsTotal = 0, tenantTotal = 0;

                string host = HttpContext.Request.Host.Host;

                string tenancyName = string.IsNullOrEmpty(model.TenancyName) ? host.Split('.')[0] : model.TenancyName;
                Logger.Info(host);
                int? tenantid = 0;
                string IconFile = "";
                var tenancy = _tenantManager.FindByTenancyName(tenancyName);
                //多租户，多数据库。域名地址不正确，则提示,(现将域名不正确不允许登录注释掉，因为有本地IP，外网IP网址登录的情况，导致不可登录，导致更新服务，平台失败)

                if (!string.IsNullOrEmpty(tenancy.ConnectionString))
                {
                    var ConnStr = SimpleStringCipher.Instance.Decrypt(tenancy.ConnectionString);
                    //判断数据库是否在集合中，是否默认数据库。防止租户已注册，但对应的数据库不存在或连接已删除，则不允许登录
                    if (!AIOServiceConsts.ConnStrings.ContainsValue(ConnStr) && !ConnStr.Equals(AIOServiceConsts.ConnectionString))
                    {
                        //检查数据库连接是否成功
                        if (!_formRepository.CheckDataBaseConnString(ConnStr))
                        {
                            throw new UserFriendlyException((int)CoreHttpStatusCode.校验失败, " 此租户数据库连接失败，请检查！", "");
                        }
                    }
                    AIOServiceConsts.CacheConnString(tenancy.Id.ToString(), ConnStr);
                    //_migrator.CreateOrMigrateForTenant(tenancy);
                }
                else
                {
                    AIOServiceConsts.CacheConnString(tenancy.Id.ToString(), AIOServiceConsts.ConnectionString);
                    //_migrator.CreateOrMigrateForTenant(tenancy);
                }
                tenantid = tenancy.Id;
                IconFile = tenancy.IconFile;
                AbpSession.Use(tenancy.Id, null);
                //var loginResult = _logInManager.LoginByWebTokenAsync(webUserId, tenancyName, false).Result;
                var loginResult = _logInManager.LoginByWebTokenAsync(webUserId, tenancyName, jObj["roleIdStr"].ToString(), false).Result;
                switch (loginResult.Result)
                {
                    case AbpLoginResultType.Success:
                        //loginResult.User.LoginInCompanyEntity = _companyRepository.FirstOrDefault(i => i.Id == loginResult.User.LoginInCompanyId);
                        break;
                    case AbpLoginResultType.InvalidPassword:
                        throw new UserFriendlyException(("用户名或密码错误，请重新输入！"));
                    case AbpLoginResultType.UserIsNotActive:
                        throw new UserFriendlyException(("此用户已被禁用！"));
                    case AbpLoginResultType.TenantIsNotActive:
                        throw new UserFriendlyException(("此租户已被禁用！"));
                    case AbpLoginResultType.InvalidTenancyName:
                        throw new UserFriendlyException(("无效的租户名称！"));
                    case AbpLoginResultType.InvalidUserNameOrEmailAddress:
                        throw new UserFriendlyException(("无法识别此用户相关信息！"));
                    default:
                        break;
                }

                string TeamStr = tenancyName;

                var accessToken = CreateAccessToken(CreateJwtClaims(loginResult.Identity, TeamStr), loginResult.User);
                return new AuthenticateResultModel
                {
                    AccessToken = accessToken,
                    EncryptedAccessToken = GetEncrpyedAccessToken(accessToken),
                    ExpireInSeconds = (int)_configuration.Expiration.TotalSeconds,
                    TenantDisplayName = _curTenant?.Name,
                    IconFile = IconFile,
                    ExpDay = expDay,
                    UserId = loginResult.User.Id,
                    FormsTotal = formsTotal,
                    TenantTotal = tenantTotal,
                    // Companys = AutoMapper.Mapper.Map<List<CompanyDto>>(loginResult.User.AllCompanys),
                    LoginInCompany = AutoMapper.Mapper.Map<CompanyDto>(loginResult.User.LoginInCompanyEntity),
                    IsReg = true    //注册成功
                };
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException((int)CoreHttpStatusCode.校验失败, (ex.Message ?? "") == "" ? "登录失败" : ex.Message);//"登陆失败",
            }
        }



        [HttpGet]
        public List<ExternalLoginProviderInfoModel> GetExternalAuthenticationProviders()
        {
            return ObjectMapper.Map<List<ExternalLoginProviderInfoModel>>(_externalAuthConfiguration.Providers);
        }

        [HttpPost]
        public async Task<ExternalAuthenticateResultModel> ExternalAuthenticate([FromBody] ExternalAuthenticateModel model)
        {
            var externalUser = await GetExternalUserInfo(model);

            var loginResult = await _logInManager.LoginAsync(new UserLoginInfo(model.AuthProvider, model.ProviderKey, model.AuthProvider), GetTenancyNameOrNull());

            switch (loginResult.Result)
            {
                case AbpLoginResultType.Success:
                    {
                        var accessToken = CreateAccessToken(CreateJwtClaims(loginResult.Identity, ""), loginResult.User);
                        return new ExternalAuthenticateResultModel
                        {
                            AccessToken = accessToken,
                            EncryptedAccessToken = GetEncrpyedAccessToken(accessToken),
                            ExpireInSeconds = (int)_configuration.Expiration.TotalSeconds
                        };
                    }
                case AbpLoginResultType.UnknownExternalLogin:
                    {
                        var newUser = await RegisterExternalUserAsync(externalUser);
                        if (!newUser.IsActive)
                        {
                            return new ExternalAuthenticateResultModel
                            {
                                WaitingForActivation = true
                            };
                        }

                        //Try to login again with newly registered user!
                        loginResult = await _logInManager.LoginAsync(new UserLoginInfo(model.AuthProvider, model.ProviderKey, model.AuthProvider), GetTenancyNameOrNull());
                        if (loginResult.Result != AbpLoginResultType.Success)
                        {
                            throw _abpLoginResultTypeHelper.CreateExceptionForFailedLoginAttempt(
                                loginResult.Result,
                                model.ProviderKey,
                                GetTenancyNameOrNull()
                            );
                        }

                        return new ExternalAuthenticateResultModel
                        {
                            AccessToken = CreateAccessToken(CreateJwtClaims(loginResult.Identity, ""), loginResult.User),
                            ExpireInSeconds = (int)_configuration.Expiration.TotalSeconds
                        };
                    }
                default:
                    {
                        throw _abpLoginResultTypeHelper.CreateExceptionForFailedLoginAttempt(
                            loginResult.Result,
                            model.ProviderKey,
                            GetTenancyNameOrNull()
                        );
                    }
            }
        }

        private async Task<User> RegisterExternalUserAsync(ExternalAuthUserInfo externalUser)
        {
            var user = await _userRegistrationManager.RegisterAsync(
                externalUser.Name,
                externalUser.Surname,
                externalUser.EmailAddress,
                externalUser.EmailAddress,
                Authorization.Users.User.CreateRandomPassword(),
                true
            );

            user.Logins = new List<UserLogin>
            {
                new UserLogin
                {
                    LoginProvider = externalUser.Provider,
                    ProviderKey = externalUser.ProviderKey,
                    TenantId = user.TenantId
                }
            };

            await CurrentUnitOfWork.SaveChangesAsync();

            return user;
        }

        private async Task<ExternalAuthUserInfo> GetExternalUserInfo(ExternalAuthenticateModel model)
        {
            var userInfo = await _externalAuthManager.GetUserInfo(model.AuthProvider, model.ProviderAccessCode);
            if (userInfo.ProviderKey != model.ProviderKey)
            {
                throw new UserFriendlyException(L("CouldNotValidateExternalUser"));
            }

            return userInfo;
        }

        private string GetTenancyNameOrNull()
        {
            if (!AbpSession.TenantId.HasValue)
            {
                return null;
            }
            _curTenant = _tenantCache.GetOrNull(AbpSession.TenantId.Value);
            return _curTenant?.TenancyName;
        }

        private async Task<AbpLoginResult<Tenant, User>> GetLoginResultAsync(string usernameOrEmailAddress, string password, string tenancyName)
        {
            var loginResult = _logInManager.LoginAsync(usernameOrEmailAddress, password, tenancyName, false).Result;
            switch (loginResult.Result)
            {
                case AbpLoginResultType.Success:
                    loginResult.User.LoginInCompanyEntity = _companyRepository.FirstOrDefault(i => i.Id == loginResult.User.LoginInCompanyId);
                    return loginResult;
                case AbpLoginResultType.InvalidPassword:
                    throw new UserFriendlyException(("用户名或密码错误，请重新输入！"));
                case AbpLoginResultType.UserIsNotActive:
                    throw new UserFriendlyException(("此用户已被禁用！"));
                case AbpLoginResultType.TenantIsNotActive:
                    throw new UserFriendlyException(("此租户已被禁用！"));
                case AbpLoginResultType.InvalidTenancyName:
                    throw new UserFriendlyException(("无效的租户名称！"));
                case AbpLoginResultType.InvalidUserNameOrEmailAddress:
                    throw new UserFriendlyException(("无法识别此用户相关信息！"));
                default:
                    throw _abpLoginResultTypeHelper.CreateExceptionForFailedLoginAttempt(loginResult.Result, usernameOrEmailAddress, tenancyName);
            }
        }

        private string CreateAccessToken(List<Claim> claims, User user, TimeSpan? expiration = null)
        {
            // 追加信息与javatoken互认
            List<Dto.FilterDto> filterDtos = new List<Dto.FilterDto>();
            List<Dto.QryColumn> columns = new List<Dto.QryColumn>();
            var _tokenInfoFromId = "07beb29b-73d2-4e09-af22-a31949892961";// token 追加信息通过form维护，若form存在则追加
            if (_configuration.AppendDataMap.Count > 0 && _formRepository.FirstOrDefault(_tokenInfoFromId) != null)
            {
                columns.Add(new Dto.QryColumn() { Id = "446a6d5c-ca3c-4ec7-96b9-e8f5996b1e09", Value = new List<string>() { user.WebUserId } });
                filterDtos.Add(new Dto.FilterDto() { ColumnList = columns });
                // var infos = _shareApp.Query(new Dto.QryFormDataInput() { FormId = _tokenInfoFromId, Filters = filterDtos });
                // if (infos.TotalCount > 0)
                // {
                //     var appendData = infos.Items[0];
                //     foreach (var item in _configuration.AppendDataMap)
                //     {
                //         if (item.Key.StartsWith("_*"))//常量，不需要从数据库取值
                //             claims.Add(new Claim(item.Key.Substring(2), item.Value));
                //         else
                //             claims.Add(new Claim(item.Key, appendData[item.Value].ToString()));
                //     }
                // }
            }

            var now = DateTime.UtcNow;
            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _configuration.Issuer,
                audience: _configuration.Audience,
                claims: claims,
                notBefore: now.Add(_configuration.NotBefore_offset),
                expires: now.Add(expiration ?? _configuration.Expiration),
                signingCredentials: _configuration.SigningCredentials
            );

            return new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);

        }

        private static List<Claim> CreateJwtClaims(ClaimsIdentity identity, string TeamStr)
        {
            identity.AddClaim(new Claim(ClaimTypes.UserData, TeamStr));
            var claims = identity.Claims.ToList();
            var nameIdClaim = claims.First(c => c.Type == ClaimTypes.NameIdentifier);

            // Specifically add the jti (random nonce), iat (issued timestamp), and sub (subject/user) claims.
            claims.AddRange(new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, nameIdClaim.Value),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.Now.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
            });
            return claims;
        }

        private string GetEncrpyedAccessToken(string accessToken)
        {
            return SimpleStringCipher.Instance.Encrypt(accessToken, AppConsts.DefaultPassPhrase);
        }


        /// <summary>
        /// 修改当前登录用户密码
        /// </summary>
        /// <returns></returns>
        [AbpAuthorize]
        [HttpPost]
        public async Task ChangePassword([FromBody] ChangePasswordModel input)
        {
            input.OldPassword = input.OldPassword.Trim();
            input.NewPassword = input.NewPassword.Trim();

            //判断旧密码是否正确
            if (string.IsNullOrWhiteSpace(input.OldPassword) || string.IsNullOrWhiteSpace(input.NewPassword))
            {
                throw new UserFriendlyException("密码不能为空");
            }

            if (input.OldPassword == input.NewPassword)
            {
                throw new UserFriendlyException("新旧密码不能相同");
            }
            //获取abp用户
            var user = await _userRepository.GetAsync(AbpSession.UserId.Value);

            //判断新密码是否正确
            var result = _passwordHasher.VerifyHashedPassword(user, user.Password, input.OldPassword);
            if (result == PasswordVerificationResult.Failed)
            {
                throw new UserFriendlyException("旧密码错误");
            }
            //新密码hash
            var hash = _passwordHasher.HashPassword(user, input.NewPassword);
            user.Password = hash;
            await _userRepository.UpdateAsync(user);
        }
    }
}
