using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Shared;
using Shared.Dtos;
using Shared.OrderModels;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IAuthenticationService = Services.Abstraction.IAuthenticationService;

namespace Services
{
    public class AuthenticationService(UserManager<User> _userManager, IOptions<JwtOptions> options, IMapper mapper) : IAuthenticationService
    {

        public async Task<bool> CheckEmailAsync(string email)
       => (await _userManager.FindByEmailAsync(email)) != null;
        public async Task<UserResultDto> GetUserByEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email)
              ?? throw new UserNotFoundException(email);
            return new(email, user.DisplayName, await CreateTokenAsync(user));
        }
        public async Task<AddressDTO> GetAddressAsync(string email)
        {
            var user = await _userManager.Users.Include(x => x.Address)
                .FirstOrDefaultAsync(x => x.Email == email)
                ?? throw new UserNotFoundException(email);
            //if (user.Address is null) throw new AddressNotFoundException(user.UserName!);


            return mapper.Map<AddressDTO>(user.Address);
        }

        public async Task<AddressDTO> UpdateAddressAsync(AddressDTO address, string email)
        {
            var user = await _userManager.Users.Include(x => x.Address)
                .FirstOrDefaultAsync(x => x.Email == email)
                ?? throw new UserNotFoundException(email);

            if (user.Address is not null) // Update 
            {
                user.Address.FirstName = address.FirstName;
                user.Address.LastName = address.LastName;
                user.Address.City = address.City;
                user.Address.Street = address.Street;
                user.Address.Country = address.Country;
            }
            else user.Address = mapper.Map<Address>(address);

            await _userManager.UpdateAsync(user);
            return mapper.Map<AddressDTO>(user.Address);
        }
        public async Task<UserResultDto> Login(LoginDto loginDto)
        {
            //check if email already exists to an account 
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user is null) throw new UnAuthorizedException();
            //check password is correct or not
            var checkPass = await _userManager.CheckPasswordAsync(user, loginDto.Password);
            if (!checkPass) throw new UnAuthorizedException();
            return new UserResultDto(user.DisplayName, await CreateTokenAsync(user), user.Email);
        }
        public async Task<UserResultDto> Register(RegisterDto registerDto)
        {
            var user = new User()
            {
                DisplayName = registerDto.DisplayName,
                Email = registerDto.Email,
                UserName = registerDto.DisplayName,
                PhoneNumber = registerDto.PhoneNumber,
            };
            var createUser = await _userManager.CreateAsync(user, registerDto.Password);
            if (!createUser.Succeeded)
            {
                var errors = createUser.Errors.Select(e => e.Description).ToList();
                throw new ValidationException(errors);
            }
            return new UserResultDto(user.DisplayName, await CreateTokenAsync(user), user.Email);
        }

        public Task SignInAsync(HttpContext context, string? scheme, ClaimsPrincipal principal, AuthenticationProperties? properties)
        {
            throw new NotImplementedException();
        }

        public Task SignOutAsync(HttpContext context, string? scheme, AuthenticationProperties? properties)
        {
            throw new NotImplementedException();
        }

        private async Task<string> CreateTokenAsync(User user)
        {
            var _jwtOptions = options.Value;
            // Set Private Claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.DisplayName),
                new Claim(ClaimTypes.Email, user.Email)
            };
            // Get Roles To Set It Into Private Claims
            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.secretKey));
            var signingCreds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken
                (
                    issuer: _jwtOptions.issuer,
                    audience: _jwtOptions.audience,
                    claims: claims,
                    expires:DateTime.UtcNow.AddDays(_jwtOptions.expirationInDays),
                    signingCredentials: signingCreds
                );
            // object member method: create instance of JwtSecurityHandler()
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
