using AIOService.Controllers;
using AIOService.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AIOService.Web.Host.Controllers
{

    [Route("api/[controller]/[action]/{form}/{operate}")]
    /// <summary>
    /// Class OperateController.
    /// Implements the <see cref="AIOService.Controllers.AIOServiceControllerBase" />
    /// </summary>
    /// <seealso cref="AIOService.Controllers.AIOServiceControllerBase" />
    public class OperateController : AIOServiceControllerBase
    {
        //[HttpGet]
        [HttpPost]

        //[Route("api/Operate/Test/{aaa}/{bbb}")]
        public string Test(string form, string operate, [FromBody] QryFormDataInput input)
        {
            string result = "";
            return result;

        }

















    }
}
