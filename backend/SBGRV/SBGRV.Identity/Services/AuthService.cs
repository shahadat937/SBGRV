using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SBGRV.Application;
using SBGRV.Application.Constants;
using SBGRV.Application.Contracts.Identity;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.User;
using SBGRV.Application.Exceptions;
using SBGRV.Application.Models.Identity;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using SBGRV.Identity.Models;
using SBGRV.Shared.Models;
using SendGrid.Helpers.Errors.Model;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Sockets;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Identity.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ISBGRVRepository<AspNetUsers> _aspNetUserRepository;
        private readonly ISBGRVRepository<AspNetUserRoles> _aspNetUserRolesRepository;
        private readonly ISBGRVRepository<AspNetRoles> _aspNetRolesRepository;
        private readonly SBGRVIdentityDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly JwtSettings _jwtSettings;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public AuthService(
    SBGRVIdentityDbContext context,
    RoleManager<IdentityRole> roleManager,
    UserManager<ApplicationUser> userManager,
    IOptions<JwtSettings> jwtSettings,
    ITokenService tokenService,
    SignInManager<ApplicationUser> signInManager,
    ISBGRVRepository<AspNetUsers> aspNetUserRepository,
    ISBGRVRepository<AspNetUserRoles> aspNetUserRolesRepository,
    ISBGRVRepository<AspNetRoles> aspNetRolesRepository,
    IHttpContextAccessor httpContextAccessor
)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context)); // NEW
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _roleManager = roleManager ?? throw new ArgumentNullException(nameof(roleManager));
            _jwtSettings = jwtSettings?.Value ?? throw new ArgumentNullException(nameof(jwtSettings));
            _signInManager = signInManager ?? throw new ArgumentNullException(nameof(signInManager));
            _aspNetUserRepository = aspNetUserRepository ?? throw new ArgumentNullException(nameof(aspNetUserRepository));
            _aspNetUserRolesRepository = aspNetUserRolesRepository ?? throw new ArgumentNullException(nameof(aspNetUserRolesRepository));
            _aspNetRolesRepository = aspNetRolesRepository ?? throw new ArgumentNullException(nameof(aspNetRolesRepository));
            _tokenService = tokenService ?? throw new ArgumentNullException(nameof(tokenService));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        }


        // Implementation of IAuthenticatedUserService
        public string UserId =>
            _httpContextAccessor.HttpContext?.User?.FindFirstValue(CustomClaimTypes.Uid) ??
            _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier) ??
            "SYSTEM";

      
        public string UserName
        {
            get
            {
                var userId = UserId;
                if (userId == "SYSTEM") return "SYSTEM";

                var user = _userManager.Users.FirstOrDefault(u => u.Id == userId);
                if (user != null)
                {
                    return $"{user.FirstName} {user.LastName}";
                }

                return "Unknown User";
            }
        }


        public async Task<AuthResponse> Login(AuthRequest request)
        {


            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Email == request.Email || x.UserName == request.Email);
            if (user == null)
            {

                throw new Application.Exceptions.NotFoundException("User", request.Email);
            }

            var result = await _signInManager.PasswordSignInAsync(user.UserName, request.Password, false, lockoutOnFailure: false);

            if (user.IsActive == false)
            {

                throw new Exception("User is not Active");
            }

            if (!result.Succeeded)
            {
                throw new Application.Exceptions.BadRequestException($"Credentials for '{request.Email} aren't valid'.");
            }


            string id = _aspNetUserRepository.Where(x => x.UserName == request.Email || x.Email == request.Email).Select(x => x.Id).FirstOrDefault();

            string role = _aspNetUserRolesRepository.Where(x => x.UserId == id).Select(x => x.RoleId).FirstOrDefault();

            string roleName = _aspNetRolesRepository.Where(x => x.Id == role).Select(x => x.Name).FirstOrDefault();

           


            JwtSecurityToken jwtSecurityToken = await GenerateToken(user, request.Remember);
            var refreshToken = _tokenService.GenerateRefreshToken();
            int duration = request.Remember == true ? _jwtSettings.RefreshTokenExpirationTime : 1;
            var refreshTokenModel = new RefreshTokenInfo
            {
                RefreshTokenInfoID = 0,
                UserID = user.Id,
                Token = refreshToken,
                ExpireAt = DateTime.Now.AddDays(duration),
                IsRevoked = false
            };
            await _context.RefreshTokenInfo.AddAsync(refreshTokenModel);
            await _context.SaveChangesAsync();


            _httpContextAccessor.HttpContext.Response.Cookies.Append("RefreshToken", refreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = refreshTokenModel.ExpireAt,
                Path = SBGRVRoutePrefix.authentication
            });


            AuthResponse response = new AuthResponse
            {
                Id = user.Id,
                Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
                RefreshToken= refreshToken,
                Email = user.Email,
                Username = user.UserName,
                Role = roleName,
                FirstName = user.FirstName,   // Assuming your ApplicationUser has FirstName
                LastName = user.LastName
            };

            return response;
        }
        public async Task<BaseCommandResponse> Register(RegistrationRequest request)
        {
            var response = new BaseCommandResponse();

            var user = new ApplicationUser
            {
                Email = request.Email ?? "",
                FirstName = request.FirstName,
                LastName = request.LastName,
                UserName = request.UserName,
                PhoneNumber = request.PhoneNumber ?? "",
                IsActive =false,
                EmailConfirmed = true,
            };

            var existingUser = await _userManager.FindByNameAsync(request.UserName);

            //IQueryable<Domain.AspNetUsers> pNoFound = _aspNetUserRepository.Where(x => x.PNo.ToLower() == request.PNo.ToLower());

            var existingEmail = await _userManager.FindByEmailAsync(request.Email);

            if (existingUser != null)
            {
                response.Success = false;
                response.Message = $"Registration Failed, UserName '{request.UserName}' already Exists.";
            }

            //else if (pNoFound.Any())
            //{
            //    response.Success = false;
            //    response.Message = $"Registration Failed, pNo '{request.PNo}' already Exists.";
            //}

            else if (existingEmail != null)
            {
                response.Success = false;
                response.Message = $"Registration Failed, Email '{request.Email}' already Exists.";
            }

            else
            {
                var result = await _userManager.CreateAsync(user, request.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Administrator");
                    response.Success = true;
                    response.Message = $"Register Successfull, UserName : '{request.UserName}'.";
                }
                else
                {
                    response.Success = false;
                    response.Message = $"Register Failed! '{result.Errors}'";
                }
            }

            return response;
        }

        private async Task<JwtSecurityToken> GenerateToken(ApplicationUser user, bool Remember)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);

            //var rolelist = _roleManager.Roles.Where(r => roles.Contains(r.Name)).Select(x => x.Id).ToList();
            var rolelist = _roleManager.Roles
    .AsEnumerable() // switch to in-memory LINQ
    .Where(r => roles.Contains(r.Name))
    .Select(x => x.Id)
    .ToList();
            string roleid = rolelist[0].ToString();

            var roleClaims = new List<Claim>();

            for (int i = 0; i < roles.Count; i++)
            {
                roleClaims.Add(new Claim(ClaimTypes.Role, roles[i]));
            }

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(CustomClaimTypes.Uid, user.Id),
                new Claim(CustomClaimTypes.Rid, roleid)
            }
            .Union(userClaims)
            .Union(roleClaims);

            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            double duration = 0;

            if (Remember)
            {
                duration = _jwtSettings.RememberDurationInMinutes;
            }
            else
            {
                duration = _jwtSettings.DurationInMinutes;
            }

            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(duration),
                signingCredentials: signingCredentials);
            return jwtSecurityToken;
        }

        public async Task<AuthResponse> GetAccessTokenFromRefreshToken(string previousAccessToken, string? refreshToken)
        {
            var authResponse = new AuthResponse();
            authResponse.Token = "Invalid";
            authResponse.RefreshToken = "Invalid";

            if (refreshToken == null)
            {
                _httpContextAccessor.HttpContext.Request.Cookies.TryGetValue("RefreshToken", out string? refreshT);
                refreshToken = refreshT;
            }

            if (refreshToken == null)
            {
                throw new UnauthorizedException("Refresh token is needed");
            }

            var tokenInfo = await _context.RefreshTokenInfo.Where(x => x.Token == refreshToken && x.IsRevoked == false).FirstOrDefaultAsync();

            if (tokenInfo == null)
            {
                throw new UnauthorizedException("Invalid refresh token");
            }

            if (tokenInfo.ExpireAt < DateTime.Now)
            {
                throw new UnauthorizedException("Refresh token expired");
            }

         

            // Extract claims from previous token
            var claims = (List<Claim>)_tokenService.GetClaimsFromToken(previousAccessToken);

            // Get values from claims
            authResponse.Id = claims.FirstOrDefault(c => c.Type == CustomClaimTypes.Uid)?.Value;
            authResponse.Role = claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            authResponse.Username = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            authResponse.Email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

            // Generate new access token
            authResponse.Token = _tokenService.GenerateAccessToken(claims);
            authResponse.RefreshToken = refreshToken;
            return authResponse;
        }
        public async Task<BaseCommandResponse> UpdateUser(UpdateUserRequest request)
        {
            var response = new BaseCommandResponse();

            var user = await _userManager.FindByIdAsync(request.Id);

            if (user == null)
            {
                response.Success = false;
                response.Message = $"User with ID '{request.Id}' not found.";
                return response;
            }

            IQueryable<Domain.AspNetUsers> existingUser = _aspNetUserRepository.Where(x => x.UserName.ToLower() == request.UserName.ToLower() && x.Id != request.Id);

            //IQueryable<Domain.AspNetUsers> pNoFound = _aspNetUserRepository.Where(x => x.PNo.ToLower() == request.PNo.ToLower() && x.Id != request.Id);

            //IQueryable<Domain.AspNetUsers> existingEmail = _aspNetUserRepository.Where(x => x.Email.ToLower() == request.Email.ToLower() && x.Id != request.Id);

            if (existingUser.Any())
            {
                response.Success = false;
                response.Message = $"Update Failed, UserName '{request.UserName}' already Exists.";
            }

            //else if (pNoFound.Any())
            //{
            //    response.Success = false;
            //    response.Message = $"Registration Failed, pNo '{request.PNo}' already Exists.";
            //}

            //else if (existingEmail.Any())
            //{
            //    response.Success = false;
            //    response.Message = $"Registration Failed, Email '{request.Email}' already Exists.";
            //}

            else
            {
                // Update user properties
                user.UserName = request.UserName;
                user.IsActive = request.IsActive;
               // user.CanEditProfile = request.CanEditProfile;


                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    response.Success = true;
                    response.Message = $"User information updated successfully.";
                }
                else
                {
                    response.Success = false;
                    response.Message = $"Failed to update user information: {string.Join(", ", result.Errors)}";
                }
            }

            return response;
        }

        public async Task<BaseCommandResponse> UpdateUserAndChangePassword(UpdateUserRequest request)
        {
            var response = new BaseCommandResponse();

            var user = await _userManager.FindByIdAsync(request.Id);

            if (user == null)
            {
                response.Success = false;
                response.Message = $"User with ID '{request.Id}' not found.";
                return response;
            }

            else
            {

                var result = await _userManager.ChangePasswordAsync(user, request.OldPassword, request.Password);

                if (result.Succeeded)
                {
                    response.Success = true;
                    response.Message = $"Password Changed successfully.";
                }
                else
                {
                    response.Success = false;
                    response.Message = $"Failed to Change: {string.Join(", ", result.Errors)}";
                }
                return response;
            }

        }


        public async Task<BaseCommandResponse> ResetPassword(UpdateUserRequest request)
        {
            var response = new BaseCommandResponse();

            var user = await _userManager.FindByIdAsync(request.Id);

            if (user == null)
            {
                response.Success = false;
                response.Message = $"User with ID '{request.Id}' not found.";
                return response;
            }

            else
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                var result = await _userManager.ResetPasswordAsync(user, token, request.Password);

                if (result.Succeeded)
                {
                    response.Success = true;
                    response.Message = $"Password Reset successfully.";
                }
                else
                {
                    response.Success = false;
                    response.Message = $"Failed to Reset: {string.Join(", ", result.Errors)}";
                }
                return response;
            }

        }

        public async Task<BaseCommandResponse> VerifyToken(VerifyTokenRequest request)
        {
            var response = new BaseCommandResponse();
            if (string.IsNullOrEmpty(request?.Token))
            {
                throw new Application.Exceptions.BadRequestException("Token must be provided");
            }

            try
            {
                var claimsPrincipal = await ValidateTokenAsync(request.Token);

                if (claimsPrincipal != null)
                {
                    var exp = claimsPrincipal.FindFirstValue("exp");

                    var expInt = Int32.Parse(exp);

                    if (expInt < DateTimeOffset.UtcNow.ToUnixTimeSeconds())
                    {
                        response.Success = false;
                        response.Message = "Invalid Token";
                        return response;
                    }
                }

                if (claimsPrincipal == null)
                {
                    response.Success = false;
                    response.Message = "Invalid Token";
                    return response;
                }

                response.Success = true;
                response.Message = "Valid Token";
                return response;
            }
            catch (UnauthorizedAccessException ex)
            {
                response.Success = false;
                response.Message = "Invalid Token";
                return response;
            }

        }

        private async Task<ClaimsPrincipal> ValidateTokenAsync(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_jwtSettings.Key);

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _jwtSettings.Issuer,
                    ValidAudience = _jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };

                // Validate token
                var principal = tokenHandler.ValidateToken(
                    token,
                    validationParameters,
                    out var validatedToken
                );

                // Ensure the token is a valid JwtSecurityToken
                if (validatedToken is JwtSecurityToken jwtToken)
                {
                    return principal; // Return the principal (valid claims)
                }

                return null; // Token is invalid
            }
            catch (SecurityTokenExpiredException)
            {
                throw new UnauthorizedAccessException("Token has expired.");
            }
            catch (SecurityTokenInvalidSignatureException)
            {
                throw new UnauthorizedAccessException("Invalid token signature.");
            }
            catch (Exception ex)
            {
                throw new UnauthorizedAccessException($"Token validation failed: {ex.Message}");
            }
        }
        public async Task<List<UserDto>> GetAllUser()
        {
            // Only select users where IsActive == true
            var activeUsers = await _userManager.Users
                .Where(u => u.IsActive)
                .ToListAsync();

            var userList = new List<UserDto>();

            foreach (var user in activeUsers)
            {
                userList.Add(new UserDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    FullName = $"{user.FirstName} {user.LastName}"
                });
            }

            return userList;
        }

      

    }
}
