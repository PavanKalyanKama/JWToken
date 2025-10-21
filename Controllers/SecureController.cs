using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWTAuthDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SecureController : ControllerBase
    {
        [Authorize]
        [HttpGet("getdata")]
        public IActionResult GetSecureData()
        {
            var username = User.Identity?.Name;
            return Ok(new
            {
                Message = "Secure data accessed successfully!",
                User = username
            });
        }
    }
}
