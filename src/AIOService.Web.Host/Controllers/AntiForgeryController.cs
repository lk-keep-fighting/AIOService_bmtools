using Microsoft.AspNetCore.Antiforgery;
using AIOService.Controllers;

namespace AIOService.Web.Host.Controllers
{
    public class AntiForgeryController : AIOServiceControllerBase
    {
        private readonly IAntiforgery _antiforgery;

        public AntiForgeryController(IAntiforgery antiforgery)
        {
            _antiforgery = antiforgery;
        }

        public void GetToken()
        {
            _antiforgery.SetCookieTokenAndHeader(HttpContext);
        }
    }
}
