using AutoMapper;
using Domain.Entities.IdentityModule;
using Domain.Exceptions;
using Domain.Exceptions.notFoundExceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using Services.Abstraction.Contracts;
using Shared.Common;
using Shared.Dtos.IdentityModule;
using Shared.Dtos.OrderModule;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace Services.Implementations
{
    public class AuthenticationService(UserManager<User> _userManager,IOptions<JwtOptions> _options ,IMapper _mapper) : IAuthenticationServices
    {
        public async Task<bool> CheckEmailExistAsync(string userEmail)
        {
           var User = await _userManager.FindByEmailAsync(userEmail);
            return User != null;
        }

        public async Task<UserResultDto> GetCurrentUserAsync(string userEmail)
        {   
            var user = await _userManager.FindByEmailAsync(userEmail)??throw new UserNotFoundException(userEmail);
            var userResultDto = new UserResultDto(user.DisplayName, await CreateTokenAsync(user), user.Email);
            return userResultDto;
            
        }

        public async Task<AddressDto> GetUserAddressAsync(string userName)
        {
            var user =  _userManager.Users.Include(u => u.Address).FirstOrDefault(u => u.Email == userName)?? throw new UserNotFoundException(userName);
            return _mapper.Map<AddressDto>(user.Address);
        }
        public async Task<AddressDto> UpdateUserAddressAsync(string userName, AddressDto Address)
        {
            var user = _userManager.Users.Include(u => u.Address).FirstOrDefault(u => u.Email == userName) ?? throw new UserNotFoundException(userName);
            if (user.Address != null)
            {
                user.Address.FirstName= Address.FirstName;
                user.Address.LastName= Address.LastName;
                user.Address.Street= Address.Street;
                user.Address.City= Address.City;
                user.Address.Country= Address.Country;
                
                
            }
            else
            {
                var address = _mapper.Map<Address>(Address);
                user.Address = address;
            }
            await _userManager.UpdateAsync(user);
            return _mapper.Map<AddressDto>(user.Address);


        }

        public async Task<UserResultDto> LoginAsync(LoginDto loginDto)
        {
            var User = await _userManager.FindByEmailAsync(loginDto.Email);
            if (User == null) throw new UnAuthorizedException();
            var result=   await _userManager.CheckPasswordAsync(User, loginDto.Password);
            if (!result) throw new UnAuthorizedException();
            return new UserResultDto(User.DisplayName, await CreateTokenAsync(User), User.Email);
            
        }

        public async Task<UserResultDto> RegisterAsync(RegisterDto registerDto)
        {
          var User = new User()
          {
              DisplayName= registerDto.DisplayName,
              Email= registerDto.Email,
              PhoneNumber= registerDto.PhoneNumber,
              UserName= registerDto.DisplayName
          };
            var Result = await _userManager.CreateAsync(User, registerDto.Password);
            if (!Result.Succeeded)
            {
                var errors = Result.Errors.Select(e=>e.Description).ToList();
                throw new ValidationException(errors);
            }
            return new UserResultDto(User.DisplayName,await CreateTokenAsync(User), User.Email);
        }


        private async Task<string> CreateTokenAsync(User user)
        {
            var JwtOptions = _options.Value;
            var Claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name,user.DisplayName),
                new Claim(ClaimTypes.Email,user.Email),
                
            };
            var Roles = await _userManager.GetRolesAsync(user);
            foreach (var Role in Roles)
                Claims.Add(new Claim(ClaimTypes.Role, Role));
            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtOptions.SecretKey));
            var SigninCreds = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(issuer: JwtOptions.Issuer, audience: JwtOptions.Audience, claims: Claims, expires: DateTime.Now.AddDays(JwtOptions.ExpirationDays), signingCredentials: SigninCreds);
            return new JwtSecurityTokenHandler ().WriteToken(token);
        }
    }
}
