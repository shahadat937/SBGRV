using SBGRV.Application.DTOS.User;
using SBGRV.Application.Models.Identity;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Contracts.Identity
{
    public interface IAuthService
    {
        Task<AuthResponse> Login(AuthRequest request);
        Task<BaseCommandResponse> Register(RegistrationRequest request);
        Task<AuthResponse> GetAccessTokenFromRefreshToken(string previousAccessToken, string? refreshToken);
        Task<BaseCommandResponse> VerifyToken(VerifyTokenRequest request);
        Task<List<UserDto>> GetAllUser();
        Task<BaseCommandResponse> UpdateUser(UpdateUserRequest request);

        string UserId { get; }
        string UserName { get; }



    }
}
