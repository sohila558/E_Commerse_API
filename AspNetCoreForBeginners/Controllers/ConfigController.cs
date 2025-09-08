using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreForBeginners.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ConfigController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ConfigController(IConfiguration configuration) 
        {
            _configuration = configuration;
        }

        [HttpGet]
        [Route("")]
        public ActionResult GetConfig() 
        {
            var Config = new 
            {
                AllowedHosts = _configuration["Allowedhosts"],
                DefaultConnection = _configuration["ConnectionStrings:DefaultConnection"]
            };
            return Ok(Config);
        }
    }
}
