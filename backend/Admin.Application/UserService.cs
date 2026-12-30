using Admin.Core.interfaces.user;
using Admin.Core.DTOs;
using Admin.Core.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Admin.Core.DTOs.users;
using Admin.Core.Global;
using System.ComponentModel;
using Admin.Application.Mappers;
using Microsoft.Extensions.Configuration;
using Admin.Core.interfaces.Position;
using Admin.Core.interfaces.department;
using Admin.Core.interfaces.refresh_token;

namespace Admin.Application
{
    public class UserService
    {

        private readonly IUserRepository<User> _userRepository;
        private readonly IPositionRepository<Position> _positionRepository;
        private readonly IDepartmentRepository<Department> _deparmentRepository;
        private readonly IRefreshToken<RefreshToken> _authService;

        private readonly IConfiguration _configuration;
        public UserService(IUserRepository<User> userRepository ,IConfiguration configuration) { 
        
        _configuration = configuration;
            _userRepository = userRepository;   
        }

      

   

        public async Task<int> AddUserAsync(AddUserDto userDto)
        {

            bool exisitingUser = await _userRepository.IsEmailTakenAsync(userDto.Email);
            if (exisitingUser)
            {

                throw new Exception($"This {userDto.Email} Email  is exist ");
            }

            var newUser = new User { 
                UserName = userDto.UserName,
                Email = userDto.Email,
                First_Name = userDto.First_Name,
                Last_Name = userDto.Last_Name,
              //  PositionId= userDto.PositionId,
               // DepartmentId = userDto.DepartmentId,
               // EmployeeNumber = userDto.EmpolyeeNumber ,
              //  ManagerId  = userDto.ManagerId ,
                Password = Hash.hashPassword(userDto.Password),
                ImageProfile = userDto.ImageProfile,
                
            };

            await _userRepository.AddAsync(newUser);

            return newUser.Id;


        }

        public async Task<bool> AssignEmpolyeNoToEmp(int userId)
        {
           // user is being search from db , find dep name + position name , assign dep + pos names + guuid ;
            var userPosition = _userRepository.GetUserPosition(userId);
            var userDepartment = _userRepository.GetUserDepartmentName(userId);
            var user = await  _userRepository.GetByIdAsync(userId);
            if (userPosition == null && userDepartment == null) 
                throw new Exception("Selected User does not belong to department or does not have position, please make sure user must have both properties");
           
            if(user.EmployeeNumber != null) throw new Exception("Selected User does have employee number ");


            string posName =  Convert.ToString(userPosition);
            string depName =  Convert.ToString(userDepartment);
            Guid generateKey = GenerateUniKey.GenerateUniqueKey();
            var createEmpNo = $"emp_{posName.Substring(0,4)}_{depName.Substring(0,4)}_{generateKey} "; // check if guuid works with string data type

            return await _userRepository.AssigningEmployeeNoToUser(userId , createEmpNo);

        }

        public async Task<bool> AssigningPositionToEmployee(AssigningPositionToEmployeeDTO positionEmpDto)
        {
            return await _userRepository.AssigningPositionToEmployee(positionEmpDto.EmployeeId, positionEmpDto.EmployeeId);   
        }


        public async Task<bool> AssigningManagertoempolyee(AssigningManagertoempolyeeDTO managerEmpDto)
        {
            return await _userRepository.AssigningManagertoEmpolyee(managerEmpDto.EmployeeId, managerEmpDto.ManagerId);
        }
        public async Task<bool> UpdateUserAsync(UpdateUserDto userDto) {

            var exisitingUser = await _userRepository.GetByIdAsync(userDto.Id);
            if (exisitingUser.Id == null)
            {

                throw new Exception($"User with  {userDto.Id} Id is not exist ");
            }

         
            exisitingUser.UserName = userDto.UserName;
            exisitingUser.Email = userDto.Email;
            exisitingUser.First_Name = userDto.First_Name;
            exisitingUser.Last_Name = userDto.Last_Name;
            exisitingUser.ImageProfile = userDto.ImageProfile != exisitingUser.ImageProfile ? userDto.ImageProfile : exisitingUser.ImageProfile;
      
            return await _userRepository.UpdateAsync(exisitingUser);

        }

      

        public async Task<UserDto> GetUserById(int id) { 
            
            var user = await _userRepository.GetByIdAsync(id);
           
            return  UserMapper.ToDto(user);
        
        }


        public async Task<UserDto> GetUserByEmail(string email)
        {

            var user = await _userRepository.FindUserByEmailAsync(email);
            return UserMapper.ToDto(user);
        }

        public async Task<UserDto> GetUserByUserName(string username)
        {

            var user = await _userRepository.FindUserByUsernameAsync(username);
            return UserMapper.ToDto(user);

        }
        public async Task<bool> ChangePasswordAsync(ChangePassDto changePassDto , string IpAddressProvider)
        {
            var user = await _userRepository.GetByIdAsync(changePassDto.ID);
            if (user == null)
            {
                throw new KeyNotFoundException($"User  not found.");
            }

        
           if (!VerifyPass.VerifyPassword(
                      changePassDto.CurrentPassowrd,
                         user.Password))
           {
                    throw new UnauthorizedAccessException(
                        "The current password is incorrect.");
           }
                // Prevent changing to the same password.
           if (VerifyPass.VerifyPassword(
                        changePassDto.NewPassword,
                        user.Password))
           {
                    throw new InvalidOperationException(
                        "The new password must be different from the current password.");
           }


            return await UpdatePasswordCoreAsync(user ,changePassDto.NewPassword , IpAddressProvider, "changed password");
         
         
        
        }

        // Called only after a valid email reset token has been verified.
       /*public async Task<bool> ResetPasswordAsync(
            string email,
            string resetToken,
            string newPassword,
            string ipAddress)
        {
            var user = await GetUserByEmail(email);

            if (user == null)
                throw new KeyNotFoundException("Invalid password reset request.");

            // This must validate the token's ownership, expiry,
            // purpose and single-use status.
            var tokenIsValid = await _passwordResetService.ValidateTokenAsync(
           user.Id,
           resetToken);

            if (!tokenIsValid)
                throw new UnauthorizedAccessException(
                    "Invalid or expired password reset link.");

            return await UpdatePasswordCoreAsync(
                user,
                newPassword,
                ipAddress,
                "Password reset through email");

        }*/

        // Called only after a valid email reset token has been verified.

        // Shared password-update implementation.
        private async Task<bool> UpdatePasswordCoreAsync(
            User user,
            string newPassword,
            string ipAddress,
            string reason)
        {
            var passwordHash = Hash.hashPassword(newPassword);

            var updated = await _userRepository.ChangePasswordAsync(
                user.Id,
                passwordHash);

            if (!updated)
                return false;

            await _authService.RevokeAllRefreshTokensForUserAsync(
                user.Id,
                ipAddress,
                reason);

            return true;
        }


        public async Task<List<UserDto>> AllUsers() { 
           var  listUsers = await _userRepository.ListAllUserAsync();
           return UsersMapper.ToDtoList(listUsers);
        }

        public async Task< List<string>> GetUserRoles(int userId)
        {
           return  await _userRepository.GetUserRolesById(userId);

        }



    }
}
