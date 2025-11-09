using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI_Test.Models;

namespace WebAPI_Test.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RankController : ControllerBase
    {
        [HttpPost("GetRanks")]
        [Authorize] // Optional JWT
        public IActionResult GetRanks([FromBody] RankRequest request)
            {
                if (string.IsNullOrWhiteSpace(request.P1))
                    return BadRequest("Parameter p1 is required.");

                if (request.P1.Length > 99)
                    return BadRequest("Parameter length must be ≤ 99 characters.");

                // แยกค่าด้วย comma และตัดช่องว่าง
                var items = request.P1.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                      .Select(x => x.Trim())
                                      .Distinct()
                                      .ToList();

                // แยกตัวอักษรกับตัวเลข
                var letters = items.Where(x => !int.TryParse(x, out _))
                                   .OrderBy(x => x, StringComparer.Ordinal)
                                   .ToList();

                var numbers = items.Where(x => int.TryParse(x, out _))
                                   .Select(x => int.Parse(x))
                                   .OrderBy(x => x)
                                   .Select(x => x.ToString())
                                   .ToList();

                // รวมตัวอักษรก่อนตัวเลข
                var sorted = letters.Concat(numbers);

                // แปลงเป็น Response
                var response = sorted.Select(x => new RankResponse { Rank = x });

                return Ok(response);
            }
        }
    }