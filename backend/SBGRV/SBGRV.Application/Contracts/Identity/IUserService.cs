using SBGRV.Application.DTOS.Common;
using SBGRV.Application.DTOS.User;
using SBGRV.Application.Models;
using SBGRV.Application.Models.Identity;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Contracts.Identity
{
    public interface IUserService
    {
        Task<List<Employee>> GetEmployees();
        Task<BaseCommandResponse> UpdateUserPassword(string userId, PasswordChangeDto userDto);
        Task<Employee> GetEmployeeByUserId(string userId);
        Task<Employee> GetEmployee(string userId);
        Task<PagedResult<UserDto>> GetUsers(QueryParams queryParams);
        Task<BaseCommandResponse> Save(string userId, CreateUserDto user);
        Task<BaseCommandResponse> UpdateUser(string userId, UpdateEmailPhoneDto user);
        Task<BaseCommandResponse> ResetPassword(string userId, CreateUserDto user);
        Task<UserDto> GetUserById(string id);
        Task<BaseCommandResponse> DeleteUser(string id);
        //Task<PagedResult<UserDto>> GetStudentUsers(QueryParams queryParams);
        Task<PagedResult<UserDto>> GetTeacherUsers(QueryParams queryParams);

        Task<List<UserDto>> GetAllUser();
        Task<UserDto> GetUserByEmail(string email);
    }
}
