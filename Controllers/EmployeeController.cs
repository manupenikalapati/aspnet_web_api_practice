

using Microsoft.AspNetCore.Mvc;

namespace MC_AspNetCoreDemoApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        //https://localhost:7016/api/Employee/GetEmployeeName1
        [HttpGet]
        [Route("GetEmployeeName1")]
        public IActionResult GetEmployeeName1()
        {
            return Ok("JOHN");
        }


        //https://localhost:7016/api/Employee/GetEmployeeName2
        [HttpGet]
        [Route("GetEmployeeName2")]
        public IActionResult GetEmployeeName2()
        {
            return Ok("PETER");
        }
    }
}
