using Microsoft.AspNetCore.Mvc;

namespace Pet2.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Test()
        {
            throw new Exception("NIGGER");
            return Ok();
        }
    } 
}
