using Microsoft.AspNetCore.Mvc;
using employee_management.DTOs;
using employee_management.Services;
using Microsoft.AspNetCore.Authorization;

namespace employee_management.Controllers;

[AllowAnonymous]
[ApiController]
[Route ( "api/[controller]" )]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController ( IAuthService authService )
    {
        _authService=authService;
    }

    [HttpPost ( "login" )]
    public async Task<IActionResult> Login ( [FromBody] LoginDto loginDto )
    {
        var response = await _authService.Login ( loginDto.Username , loginDto.Password );
        if (response==null)
        {
            return Unauthorized ();
        }

        return Ok ( response );
    }

    [HttpPost ( "register" )]
    public async Task<IActionResult> Register ( [FromBody] RegisterDto registerDto )
    {
        var result = await _authService.Register ( registerDto );
        if (!result.Success)
        {
            return BadRequest ( result );
        }

        return Ok ( result );
    }

    [Authorize]
    [HttpGet ( "current-user" )]
    public IActionResult GetCurrentUser ( )
    {
        return Ok ( _authService.GetCurrentUser () );
    }
}