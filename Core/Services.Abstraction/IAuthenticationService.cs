using Shared.Dtos;
using Shared.OrderModels;

namespace Services.Abstraction
{
    public interface IAuthenticationService
    {
        public Task<UserResultDto> Login(LoginDto loginDto);
        public Task<UserResultDto> Register(RegisterDto registerDto);
        Task<UserResultDto> GetUserByEmailAsync(string email);
        Task<bool> CheckEmailAsync(string email);
        Task<AddressDTO> GetAddressAsync(string email);
        Task<AddressDTO> UpdateAddressAsync(AddressDTO address, string email);
    }
}
