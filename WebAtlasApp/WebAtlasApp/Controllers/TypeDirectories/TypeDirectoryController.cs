using Application.Services.Types;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAtlasApp.Controllers.TypeDirectories
{
    [Route("api/[controller]")]
    [ApiController]
    public class TypeDirectoryController : ControllerBase
    {
        private readonly TypeDirectoryService _service;

        public TypeDirectoryController(TypeDirectoryService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll(CancellationToken cancellationToken)
        {
            return Ok(_service.GetAllAsync(cancellationToken));
        }
    }
}
