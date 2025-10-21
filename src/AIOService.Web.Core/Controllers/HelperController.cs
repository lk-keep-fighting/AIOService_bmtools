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
using System.Xml.Linq;

namespace AIOService.Controllers
{
    [Route("api/[controller]/[action]")]
    public class HelperController : AIOServiceControllerBase
    {
        public HelperController(
          
            )
        {
           
        }

        /// <summary>
        /// 检查是否有同名方法会造成swaggerui无法解析
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public List<string> CheckAppXml()
        {
            Dictionary<string, string> nodes = new Dictionary<string, string>();
            var x = XDocument.Load(System.Environment.CurrentDirectory + "/bin/Debug/netcoreapp2.1/AIOService.Application.xml");
            XElement members = (XElement)((XElement)x.FirstNode).LastNode;
            XNode m = members.FirstNode;
            var nxtM = m.NextNode;
            var sameName = new List<string>();
            while (nxtM != null)
            {
                if (nxtM is XElement)
                {
                    var name = ((XElement)nxtM).Attribute("name").Value.Split('(')[0];
                    if (!nodes.Keys.Contains(name))
                    {
                        nodes.Add(name, "");
                    }
                    else
                    {
                        sameName.Add(name);
                    }
                }
                nxtM = nxtM.NextNode;
            }
            // foreach (var item in members.)
            // {
            //     nodes.Add(item.Attribute("name").Value);
            // }
            return sameName;
        }
    }
}
