using IPLMGMT.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IPLMGMT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        public IActionResult Create()
        {
            return Ok(ResourceMessage.GetMessage(ResourceConstant.Add, ResourceConstant.CountryEntity));
        }
    }
}
