using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using employee_management.Data;
using employee_management.DTOs;
using employee_management.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace employee_management.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _config;
    private readonly IMapper _mapper;

    public AuthService ( ApplicationDbContext context , IConfiguration config , IMapper mapper )
    {
        _context=context;
        _config=config;
        _mapper=mapper;
    }

    public async Task<AuthResponseDto> Login ( string username , string password )
    {
        var user = await _context.Users.FirstOrDefaultAsync ( u => u.Username.ToLower ()==username.ToLower () );
        if (user==null||!VerifyPasswordHash ( password , user.PasswordHash ))
        {
            return null;
        }

        return new AuthResponseDto
        {
            Username=user.Username ,
            Token=GenerateJwtToken ( user ) ,
            Role=user.Role
        };
    }

    public async Task<ServiceResponse<AuthResponseDto>> Register ( RegisterDto registerDto )
    {
        var response = new ServiceResponse<AuthResponseDto> ();

        if (await UserExists ( registerDto.Username ))
        {
            response.Success=false;
            response.Message="Username already exists";
            return response;
        }

        if (await EmailExists ( registerDto.Email ))
        {
            response.Success=false;
            response.Message="Email already exists";
            return response;
        }

        var user = new User
        {
            Username=registerDto.Username ,
            Email=registerDto.Email ,
            Role=registerDto.Role??"User"
        };

        user.PasswordHash=CreatePasswordHash ( registerDto.Password );

        _context.Users.Add ( user );
        await _context.SaveChangesAsync ();

        response.Data=new AuthResponseDto
        {
            Username=user.Username ,
            Token=GenerateJwtToken ( user ) ,
            Role=user.Role
        };

        return response;
    }

    public UserResponseDto GetCurrentUser ( )
    {
        var identity = HttpContextAccessor.HttpContext?.User.Identity as ClaimsIdentity;
        if (identity==null)
        {
            return null;
        }

        var userClaims = identity.Claims;
        return new UserResponseDto
        {
            Username=userClaims.FirstOrDefault ( c => c.Type==ClaimTypes.NameIdentifier )?.Value ,
            Email=userClaims.FirstOrDefault ( c => c.Type==ClaimTypes.Email )?.Value ,
            Role=userClaims.FirstOrDefault ( c => c.Type==ClaimTypes.Role )?.Value
        };
    }

    private async Task<bool> UserExists ( string username )
    {
        return await _context.Users.AnyAsync ( u => u.Username.ToLower ()==username.ToLower () );
    }

    private async Task<bool> EmailExists ( string email )
    {
        return await _context.Users.AnyAsync ( u => u.Email.ToLower ()==email.ToLower () );
    }

    private string CreatePasswordHash ( string password )
    {
        return BCrypt.Net.BCrypt.HashPassword ( password );
    }

    private bool VerifyPasswordHash ( string password , string storedHash )
    {
        return BCrypt.Net.BCrypt.Verify ( password , storedHash );
    }

    private string GenerateJwtToken ( User user )
    {
        var securityKey = new SymmetricSecurityKey ( Encoding.UTF8.GetBytes ( _config["AppSettings:Token"] ) );
        var credentials = new SigningCredentials ( securityKey , SecurityAlgorithms.HmacSha512Signature );

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject=new ClaimsIdentity ( claims ) ,
            Expires=DateTime.Now.AddDays ( 1 ) ,
            SigningCredentials=credentials
        };

        var tokenHandler = new JwtSecurityTokenHandler ();
        var token = tokenHandler.CreateToken ( tokenDescriptor );

        return tokenHandler.WriteToken ( token );
    }
}