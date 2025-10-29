using Mas.Api.Core;
using Mas.Api.Core.Implementation;
using Mas.Api.Core.Interface;
using Mas.Api.Core.Models;
using Mas.Api.WebApi.Middleware;
using Mas.Common.Logging;
using Mas.Common.Logging.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace Mas.Api.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [MachineCredential]
    public class WorkstationController : ControllerBase
    {
        private readonly IWorkstationService _workstationService;
        private readonly IMasLogger<WorkstationController> _logger;
        public WorkstationController(IWorkstationService workstationService,
            IMasLogger<WorkstationController> logger)
        {
            _workstationService = workstationService;
            _logger = logger;
        }

        [HttpGet("GetWorkStationConfig")]
        public async Task<IActionResult> GetWorkStationConfig()
        {
            var machineName = HttpContext.Request.Headers[Constants.MachineNameHeader].ToString();
            if(string.IsNullOrEmpty(machineName))
            {
                _logger.LogWarning("Machine name header is missing in the request.");
                return BadRequest(new ActionResponse
                {
                    Success = false,
                    Message = Constants.InvalidRequest
                });
            }

            var response = await _workstationService.GetWorkstationConfig(machineName);
            return ResponseMapper.MapResponse(response);
        }
    }
}
