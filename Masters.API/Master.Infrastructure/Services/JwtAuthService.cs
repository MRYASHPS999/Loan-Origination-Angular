using AutoMapper;
using Masters.Application.Interface;
using Masters.Infrastructure.Data;
using Masters.Domain.DTO;
using Masters.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Infrastructure.Services
{
    public class JwtAuthService : IJwtAuthService
    {

        private readonly ApplicationDbContext db;
        private readonly IMapper mapper;
        private readonly PasswordHasher<Users> passwordHasher;
        private readonly IConfiguration config;

        public JwtAuthService(ApplicationDbContext db, IMapper mapper, IConfiguration config)
        {
            this.db = db;
            this.mapper = mapper;
            this.passwordHasher = new PasswordHasher<Users>();
            this.config = config;
        }

        public LoginAuthDTO AuthenticateUser(LoginDTO loginDto)
        {

            var user = db.users
                .Include(u => u.userRoles)
                    .ThenInclude(ur => ur.roles)
                .FirstOrDefault(u =>
                    u.Username == loginDto.UsernameOrEmail || u.Email == loginDto.UsernameOrEmail);

            if (user == null || !user.IsActive)
                return null;

            var passwordResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password);
            if (passwordResult == PasswordVerificationResult.Failed)
                return null;

            var key = Encoding.UTF8.GetBytes(config["Jwt:Key"]);

            var claims = new List<Claim>
            {
                new Claim("UserId", user.UserId.ToString()),
                new Claim("Username", user.Username)
            };

            // Add roles as claims
            foreach (var userRole in user.userRoles.Where(ur => ur.roles != null && ur.roles.IsActive))
            {


                //claims.Add(new Claim(ClaimTypes.Role, userRole.roles.RoleName));
                claims.Add(new Claim("role", userRole.roles.RoleName));



            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(
                        new SymmetricSecurityKey(key),
                        SecurityAlgorithms.HmacSha256Signature
                    ),
                Issuer = config["Jwt:Issuer"],
                Audience = config["Jwt:Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var jwt = tokenHandler.WriteToken(token);

            return new LoginAuthDTO
            {
                UserId = user.UserId,
                Username = user.Username,
                Token = jwt
            };
        }


    }

}
