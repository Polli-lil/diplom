using Application.Services.Directories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAtlasApp.Controllers.CreatureDirectories
{
    [Route("api/[controller]")]
    [ApiController]
    public class CreatureDirectoryController : ControllerBase
    {
        private readonly ICreatureDirectoryService _service;
        public CreatureDirectoryController(ICreatureDirectoryService service) 
        { 
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll(int typeId, CancellationToken cancellationToken)
        {
            return Ok(_service.GetAllAsync(typeId, cancellationToken));
        }
    }
}
