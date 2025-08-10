using AutoMapper;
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
using TaskManagment.Domain.Aggregates.DeveloperAggregate;
using TaskManagment.Domain.Aggregates.ProjectAggregate;
using TaskManagment.Infrastructure.DataAccess;

namespace TaskManagment.Infrastructure.Repositories
{
    public class DeveloperRepository : IDeveloperRepository
    {
        private readonly AppDbContext _dbContext;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        public DeveloperRepository(AppDbContext dbContext, IConfiguration configuration, IMapper mapper)
        {
            _dbContext = dbContext;
            _configuration = configuration;
            _mapper = mapper;
        }

        public async Task<Developer> CreateDeveloperAsync(Developer createDeveloper)
        {
            if (await IsEmailAlreadyExists(createDeveloper.Email) || await IsUsernameAlreadyExists(createDeveloper.UserName))
            {
                throw new InvalidOperationException("Email or username already exists");
            }
            _dbContext.Developers.Add(createDeveloper);
            await _dbContext.SaveChangesAsync();
            return createDeveloper;
        }


        public async Task<bool> IsEmailAlreadyExists(string email)
        {
            return await _dbContext.Developers.AnyAsync(u => u.Email == email);
        }

        public async Task<bool> IsUsernameAlreadyExists(string username)
        {
            return await _dbContext.Developers.AnyAsync(u => u.UserName == username);
        }

        public async Task DeleteDeveloperAsync(Developer deleteDepartment)
        {
            _dbContext.Developers.Remove(deleteDepartment);
            await _dbContext.SaveChangesAsync();
        }

        public async Task EditDeveloperAsync(Developer newDeveloperValues)
        {
            var developerEntity = await _dbContext.Developers.FindAsync(newDeveloperValues.Id);

            if (developerEntity != null)
            {
                _mapper.Map(newDeveloperValues, developerEntity);
                await _dbContext.SaveChangesAsync();
            }
            else
            {
                Console.WriteLine("Developer not found");
            }
        }

        public async Task<List<Developer>> GetAllDevelopersAsync()
        {
            return await _dbContext.Developers.Include(d=>d.Address).ToListAsync();
        }

        public async Task<Developer> GetDeveloperByIdAsync(int developerId)
        {
            return await _dbContext.Developers.FirstOrDefaultAsync(d => d.Id == developerId);
        }

        public async Task<string?> AuthenticateAsync(string username, string password)
        {
            var user = await _dbContext.Developers.FirstOrDefaultAsync(u => u.UserName == username && u.Password == password);

            if (user != null)
            {
                return GenerateJwtToken(user);
            }

            return null;
        }

        private string GenerateJwtToken(Developer user)
        {
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetSection("AppSettings:SecretKey").Value));
            var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
        {
            new Claim("Name", user.UserName),
            new Claim("Role", user.RoleId.ToString()),
            new Claim("DeveloperId", user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Iss, _configuration.GetSection("AppSettings:Issuer").Value),
            new Claim(JwtRegisteredClaimNames.Aud, _configuration.GetSection("AppSettings:Audience").Value)
        };

            var tokenOptions = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: signinCredentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenOptions);
            return tokenString;
        }

        public async Task<List<Developer>> GetDeveloperByIdAsync(List<int> developerId)
        {
            var developers = await _dbContext.Developers
                .Where(dev => developerId.Contains(dev.Id))
                .ToListAsync();

            return developers;

        }
    }
}
