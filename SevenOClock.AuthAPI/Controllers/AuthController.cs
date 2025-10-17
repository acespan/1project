using Microsoft.AspNetCore.Mvc;
using SevenOClock.AuthAPI.Application.UseCases;

namespace SevenOClock.AuthAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        [HttpPost("request-otp")]
        public async Task<IActionResult> RequestOtp([FromServices] RequestOtp useCase, [FromBody] RequestOtpRequest req)
        {
            await useCase.HandleAsync(req.Phone);
            return Ok(new { message = "OTP sent" });
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromServices] VerifyOtpAndIssueToken useCase, [FromBody] VerifyOtpRequest req)
        {
            var (jwt, userId) = await useCase.HandleAsync(req.Phone, req.Code);
            return Ok(new { token = jwt, userId });
        }
    }
    public record RequestOtpRequest(string Phone);
    public record VerifyOtpRequest(string Phone, string Code);
}
