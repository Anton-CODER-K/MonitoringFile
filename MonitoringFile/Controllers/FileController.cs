using Microsoft.AspNetCore.Mvc;
using MonitoringFile.Services;

namespace MonitoringFile.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController : ControllerBase
    {
        private readonly FileService _service;

        public FileController(FileService service)
        {
            _service = service;
        }

        [HttpGet("count")]
        public IActionResult Count()
        {
            var count = _service.CountLines();
            return Ok(count);
        }

        [HttpGet("export")]
        public IActionResult Export()
        {
            var result = _service.Export();

            if (result == null)
                return NotFound();

            return File(result.Value.file, "text/csv", result.Value.fileName);
        }
    }
}
