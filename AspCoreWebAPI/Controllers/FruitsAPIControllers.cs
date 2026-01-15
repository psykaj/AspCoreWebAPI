using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AspCoreWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FruitsAPIControllers : ControllerBase
    {
        public List<string> Fruits = new List<string>()
        {
            "Apple",
            "Mango",
            "Banana",
            "Cherry",
            "Grapes"
        };

        [HttpGet]
        public List<string> getFruits()
        {
            return Fruits;
        }
    }
}
