
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Api.Filters
{
    public class RequireAuthFilter : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var header = context.HttpContext.Request.Headers;

            if (!header.TryGetValue("Authorization", out var tokenHeader))
            {
                context.Result = new UnauthorizedObjectResult(new
                {
                    Message = "Debe proporcionar un token de autenticación"
                });

                return;
            }

            var token = tokenHeader.ToString().Replace("Bearer ", "");
            var handler = new JwtSecurityTokenHandler();

            try
            {
                var jwtSecurityToken = handler.ReadJwtToken(token);

                if(jwtSecurityToken.ValidTo < DateTime.Now)
                {
                    context.Result = new UnauthorizedObjectResult(new
                    {
                        Message = "Token de autenticación caducado"
                    });

                    return;
                }
            }
            catch
            {
                context.Result = new UnauthorizedObjectResult(new
                {
                    Message = "Token de autenticación no válido"
                });
            }
        }
    }
}
