using System.Net;
using Microsoft.AspNetCore.Mvc;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Utils;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Controllers
{
    public abstract class ApiControllerBase : ControllerBase
    {
        [NonAction]
        protected User GetCurrentUser() => HttpContext.GetCurrentUserInfo().User();

        [NonAction]
        public ObjectResult BadRequestProblemResult(string detail) => Problem(detail: detail, statusCode: (int)HttpStatusCode.BadRequest);
    }
}
