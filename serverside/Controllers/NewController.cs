using Microsoft.AspNetCore.Mvc;


namespace serverside.Controllers
{
    [ApiController]
    [Route("api/[Controller]")] 
        public class Newcontroller : Controller 
        {
            [HttpGet]
            public ActionResult<string>GetHi()
            {
                return Ok("Angel Claire:");
            }
        }
    
}
