using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Web;

namespace WebBanHangOnline.Models
{
    public class Authentication
    {
        public static string GenerateJwtToken(string username, List<string> roles)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, username)

            };

            roles.ForEach (role =>
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            });

            var strkey = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["config:JwtKey"]);

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["config:JwtKey"])));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.Now.AddDays(Convert.ToDouble(Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["config:JwtExpireDays"])));

            var token = new JwtSecurityToken(
                Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["config:JwtIssuer"]),
                Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["config:JwtAudience"]),
                claims,
                expires: expires,
                signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public static string ValidateToken(string token)
        {
            if (token == null) return null;

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["config:JwtKey"]));
            try
            {
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,

                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validateToken);

                var jwtToken = (JwtSecurityToken)validateToken;
                var jti = jwtToken.Claims.First(claims => claims.Type == "jti").Value;
                var username = jwtToken.Claims.First(sub => sub.Type == "sub").Value;

                return username;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}