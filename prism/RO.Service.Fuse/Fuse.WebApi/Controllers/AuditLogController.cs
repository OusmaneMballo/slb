using Microsoft.AspNetCore.Mvc;
using Slb.Prism.RO.Service.Fuse.WebApi.DB;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Services;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Controllers
{
    [Route("api")]
    [ApiController]
    public class AuditLogController : ApiControllerBase
    {
        private readonly IAuditLogService _auditLogService;
        public AuditLogController(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        [HttpGet("auditlogs/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AuditLogEntry[]))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        public IActionResult Get(string entityId) => Ok(_auditLogService.List(entityId));

    }
}
