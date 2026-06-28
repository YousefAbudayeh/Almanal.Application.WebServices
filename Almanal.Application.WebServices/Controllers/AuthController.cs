using Almanal.Application.Common.Dto.Requests;
using Almanal.Application.Common.Dto.Responses;
using Almanal.Application.Common.Extensions;
using Almanal.Application.Common.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Almanal.Application.WebServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserAuthService userAuthService;
        private readonly IStringLocalizer<SharedResource> localizer;

        public AuthController(IUserAuthService userAuthService, IStringLocalizer<SharedResource> localizer)
        {
            this.userAuthService = userAuthService;
            this.localizer = localizer;
        }

        [HttpPost("register")]
        [ProducesResponseType(typeof(Response), StatusCodes.Status201Created)]
        public async Task<IActionResult> Register([FromBody] RegistrationRequest request)
        {
            var result = await this.userAuthService.Register(request);

            return this.HttpContext.ToJsonResult(result, this.localizer);
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(Response), StatusCodes.Status201Created)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await this.userAuthService.Login(request);

            return this.HttpContext.ToJsonResult(result, this.localizer);
        }
    }
}