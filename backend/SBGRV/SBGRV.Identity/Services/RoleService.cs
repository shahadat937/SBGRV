using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using SBGRV.Application.Contracts.Identity;
using SBGRV.Application.Contracts.Persistence;
using SBGRV.Application.DTOS.Role;
using SBGRV.Application.Models.Identity;
using SBGRV.Application.Responses;
using SBGRV.Domain;
using SBGRV.Identity.Models;
using SBGRV.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Identity.Services
{
    public class RoleService : IRoleService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ISBGRVRepository<AspNetUsers> _aspNetUserRepository;
        private readonly ISBGRVRepository<AspNetUserRoles> _aspNetUserRolesRepository;
        private readonly ISBGRVRepository<AspNetRoles> _aspNetRolesRepository;
        private readonly JwtSettings _jwtSettings;

        public RoleService(
            RoleManager<IdentityRole> roleManager, 
            UserManager<ApplicationUser> userManager,
            IOptions<JwtSettings> jwtSettings,
            SignInManager<ApplicationUser> signInManager,
            ISBGRVRepository<AspNetUsers> aspNetUserRepository,
            ISBGRVRepository<AspNetUserRoles> aspNetUserRolesRepository,
            ISBGRVRepository<AspNetRoles> aspNetRolesRepository)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _jwtSettings = jwtSettings.Value;
            _signInManager = signInManager;
            _aspNetUserRepository = aspNetUserRepository;
            _aspNetUserRolesRepository = aspNetUserRolesRepository;
            _aspNetRolesRepository = aspNetRolesRepository;
        }

        public Task<List<SelectedModel>> GetSelectedAllRoleList()
        {
            throw new NotImplementedException();
        }

     

        public Task<List<SelectedModel>> GetSelectedRoleList()
        {
            throw new NotImplementedException();
        }

        public async Task<BaseCommandResponse> Save(CreateRoleDto request)
        {
            var response = new BaseCommandResponse();

            var role = new ApplicationRole
            {
                Name = request.RoleName
            };

            var existingRole = await _roleManager.FindByNameAsync(request.RoleName);

            if (existingRole != null)
            {
                response.Success = false;
                response.Message = $"Creation Failed, RoleName '{request.RoleName}' already Exists.";
            }

            else
            {
                var result = await _roleManager.CreateAsync(role);

                if (result.Succeeded)
                {
                    response.Success = true;
                    response.Message = $"Creation Successfull, RoleName : '{request.RoleName}'.";
                }
                else
                {
                    response.Success = false;
                    response.Message = $"Creation Failed! '{result.Errors}'";
                }
            }

            return response;
            //throw new NotImplementedException();

        }

        public async Task<BaseCommandResponse> Update(AspNetRolesDto request)
        {
            var response = new BaseCommandResponse();

            var roles = await _roleManager.FindByIdAsync(request.Id);

            if (roles == null)
            {
                response.Success = false;
                response.Message = $"Update Failed, Role Not Found.";
            }

            var findRoles = _aspNetRolesRepository.Where(x => x.Name == request.Name && x.Id != request.Id);

            if (findRoles.Any())
            {
                response.Success = false;
                response.Message = $"Update Failed, RoleName '{request.Name}' already Exists.";
            }

            else
            {
                roles.Name = request.Name;

                var result = await _roleManager.UpdateAsync(roles);


                if (result.Succeeded)
                {
                    response.Success = true;
                    response.Message = $"Update Successfull, RoleName : '{request.Name}'.";
                }
                else
                {
                    response.Success = false;
                    response.Message = $"Update Failed! '{result.Errors}'";
                }
            }

            return response;
        }
        public async Task<BaseCommandResponse> Delete(string id)
        {
            var response = new BaseCommandResponse();

            var role = new ApplicationRole
            {
                Id = id
            };


            var existingRole = await _roleManager.FindByIdAsync(id);

            if (existingRole == null)
            {
                response.Success = false;
                response.Message = $"Delete Failed, Role Not Found.";
            }

            else
            {
                var result = await _roleManager.DeleteAsync(existingRole);


                if (result.Succeeded)
                {
                    response.Success = true;
                    response.Message = $"Delete Successfull.";
                }
                else
                {
                    response.Success = false;
                    response.Message = $"Delete Failed! '{result.Errors}'";
                }
            }

            return response;
        }



        public async Task<object> Get()
        {
            var result = _aspNetRolesRepository.Where(x => true);

            return result;
        }

        //public async Task<object> GetById(string Id)
        //{
        //    var roles = await _roleManager.FindByIdAsync(Id);

        //    return roles;
        //}

        public async Task<object> GetById(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return new { Success = false, Message = "Role ID cannot be null or empty." };

            var role = await _roleManager.FindByIdAsync(id);

            if (role == null)
                return new { Success = false, Message = $"Role with ID '{id}' was not found." };

            return new { Success = true, Data = role };
        }



    }
}
