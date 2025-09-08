using AspNetCoreForBeginners.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AspNetCoreForBeginners.Controllers
{
    [ApiController]
    [Route("Controller")]
    public class UsersController(JwtOptions jwtOptions, ApplicationDbContext dbContext) : ControllerBase
    {
        [HttpPost]
        [Route("auth")]
        public ActionResult<string> AuthenticationUser(AuthenticationRequest request) 
        {
            var User = dbContext.Set<Users>().FirstOrDefault(x => x.Name == request.UserName &&
            x.Password == request.Password);
            if (User == null)
                return Unauthorized();

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = jwtOptions.Issuer,
                Audience = jwtOptions.Audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Signingkey)),
                SecurityAlgorithms.HmacSha256),
                Subject = new ClaimsIdentity(new Claim[] 
                {
                    new(ClaimTypes.NameIdentifier, request.UserName),
                    new(ClaimTypes.Email, "a@b.com")
                })
            };
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var accessToken = tokenHandler.WriteToken(securityToken);
            return Ok(accessToken);
        }

    }
}
