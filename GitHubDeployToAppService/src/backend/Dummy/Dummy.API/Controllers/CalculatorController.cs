using Dummy.Application;
using Microsoft.AspNetCore.Mvc;

namespace Dummy.API.Controllers
{
    [ApiController]
    public class CalculatorController : Controller
    {
        [HttpGet("add")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        public IActionResult Add(
            [FromServices] ICalculator calculator,
            [FromQuery] int x,
            [FromQuery] int y)
        {
            var result = calculator.Add(x, y);

            return Ok(result);
        }
    }
}
