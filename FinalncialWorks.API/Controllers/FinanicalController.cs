using Microsoft.AspNetCore.Mvc;

namespace FinalncialWorks.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FinanicalController : ControllerBase
    {

        [HttpGet]
        [Route("GetCompanyRevenueDetails")]
        public IActionResult getData()
        {
            return Ok("From 2026 200k Dollers");
        }
    }
}
