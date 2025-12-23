using SecureAPI_JWT.Models;

namespace SecureAPI_JWT.Services
{
    public interface IAuthService
    {
        Task<AuthModel> RegisterAsync(RegisterModel model);
        Task<AuthModel> GetTokenAsyn(TokenRequestModel model);
        Task<string> AddRoleAsync(AddRoleModel model);   

    }
}
