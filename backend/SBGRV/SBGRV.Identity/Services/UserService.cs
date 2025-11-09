using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SBGRV.Application.Contracts.Identity;
using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.User;
using SBGRV.Application.Models;
using SBGRV.Application.Models.Identity;
using SBGRV.Application.Responses;
using SBGRV.Identity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SBGRV.Identity.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
        }

        public Task<BaseCommandResponse> DeleteUser(string id)
        {
            throw new NotImplementedException();
        }

        public Task<Employee> GetEmployee(string userId)
        {
            throw new NotImplementedException();
        }

        public Task<Employee> GetEmployeeByUserId(string userId)
        {
            throw new NotImplementedException();
        }

        public Task<List<Employee>> GetEmployees()
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<UserDto>> GetTeacherUsers(QueryParams queryParams)
        {
            throw new NotImplementedException();
        }

        public Task<UserDto> GetUserById(string id)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<UserDto>> GetUsers(QueryParams queryParams)
        {
            throw new NotImplementedException();
        }

        public Task<BaseCommandResponse> ResetPassword(string userId, CreateUserDto user)
        {
            throw new NotImplementedException();
        }

        public Task<BaseCommandResponse> Save(string userId, CreateUserDto user)
        {
            throw new NotImplementedException();
        }

        public Task<BaseCommandResponse> UpdateUser(string userId, UpdateEmailPhoneDto user)
        {
            throw new NotImplementedException();
        }

        public Task<BaseCommandResponse> UpdateUserPassword(string userId, PasswordChangeDto userDto)
        {
            throw new NotImplementedException();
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
        public async Task<UserDto> GetUserByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be null or empty.", nameof(email));

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                // Fallback: case-insensitive search
                user = await _userManager.Users
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
            }

            if (user == null)
                throw new KeyNotFoundException($"User with email '{email}' not found.");

            return new UserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                FullName = $"{user.FirstName} {user.LastName}",
               
            };
        }
    }
}