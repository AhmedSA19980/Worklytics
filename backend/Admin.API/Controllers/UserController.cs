using Admin.Application;
using Admin.Core.DTOs.users;
using Admin.Core.interfaces.clientprovider;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Admin.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly UserService _userService;
        private readonly ClientIpProvider _clientIpProvider;

        public UserController(UserService userService) { 
        
            _userService = userService; 
        }

        [Authorize(Policy = "OnwerOnly")]
        [HttpGet("getUserByEmail", Name = "getUserByEmail")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserDto>> GetUserByEmail(string email)
        {

            if (string.IsNullOrEmpty(email))
            {
                return BadRequest($"Empty email Field is not accepted");
            }

            UserDto user = await _userService.GetUserByEmail(email);

            if (user == null)
            {
                return NotFound($"user data is null.");
            }
            return Ok(user);

        }

        [AllowAnonymous]
        [HttpPost("addUser", Name = "addUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>> AddUser(AddUserDto user)
        {
            if (user== null || string.IsNullOrEmpty(user.Email) || string.IsNullOrEmpty(user.UserName) ||
                string.IsNullOrEmpty(user.First_Name) || string.IsNullOrEmpty(user.Last_Name) )
            {
                return BadRequest($"All field are required");
            }


            int newUser = await _userService.AddUserAsync(user);

            return CreatedAtRoute(
                     "AddUser",
                     new { Id = newUser } // used for Location header
                    
                 );

        }


        [Authorize(Policy = "OnwerOnly")]
        [HttpPatch("updateUser", Name = "updateUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> UpdateUser(UpdateUserDto user)
        {
            if (user == null || string.IsNullOrEmpty(user.Email) || string.IsNullOrEmpty(user.UserName) ||
                string.IsNullOrEmpty(user.First_Name) || string.IsNullOrEmpty(user.Last_Name))
            {
                return BadRequest($"All field are required");
            }


            bool newUser = await _userService.UpdateUserAsync(user);

            return newUser == true ? Ok($"{user.Id} user is Update"): Ok($"{user.Id} user is Failed");

        }

        [Authorize(Policy = "OnwerOnly")]
        [HttpPatch("changePassword", Name = "changePassword")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>> changePassword(ChangePassDto password)
        {
            if (password == null || string.IsNullOrEmpty(password.NewPassword) || password.ID < 0 
               )
            {
                return BadRequest($"All fields are required / Non negative numeric is accpeted for Id");
            }

           var clientIpAddress =  _clientIpProvider.GetClientIpAddress();
            bool newUser = await _userService.ChangePasswordAsync(password , clientIpAddress);

            return newUser == true ? Ok($"{password.ID} user password is Update") : Ok($"{password.ID} user password is Failed to update");

        }


        [Authorize]
        [HttpGet("getUserByUsername", Name = "getUserByUsername")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GeneralUserDTO>> GetUserByusername(string username)
        {

            if (string.IsNullOrEmpty(username))
            {
                return BadRequest($"Empty username Field is not accepted");
            }

            UserDto user = await _userService.GetUserByUserName(username);

            if (user == null)
            {
                return NotFound($"user data is null.");
            }
            return Ok(user);

        }

        [Authorize(Policy = "AdminOrManagerOrHR")]
        [HttpGet("getUserByUserId", Name = "getUserByUserId")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserDto>> GetUserByuserId(int userId)
        {

            if (userId < 0)
            {
                return BadRequest($"Id cannot accept negative numeric");
            }

            UserDto user = await _userService.GetUserById(userId);

            if (user == null)
            {
                return NotFound($"user data is null.");
            }
            return Ok(user);

        }


        [Authorize]
        [HttpGet("allUser", Name = "allUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<GeneralUserDTO>>> AllUser()
        {
            List<UserDto> users = await _userService.AllUsers();

            if (users == null)
            {
                return NotFound($"users data are null.");
            }
            return Ok(users);

        }

        [Authorize(Policy = "AdminOnly")]
        [HttpGet("userRoles", Name = "userRoles")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<string>>> userRoles(int userInt)
        {
            List<string> userRoles = await _userService.GetUserRoles(userInt);

            if (userRoles == null)
            {
                return NotFound($"users data are null.");
            }
            return Ok(userRoles);
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpPatch("AssignEmpolyeNoToEmp", Name = "AssignEmpolyeNoToEmp")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GenerateEmployeeNumberResDTO>> AssignEmpolyeNoToEmp(int userId)
        {
            if (userId <= 0 )
            {
                return BadRequest("Non negative numeric is accpeted for Id");
            }

            bool result = await _userService.AssignEmpolyeNoToEmp(userId);

            if (result == null) { return NotFound("Employee not found."); }

            return
                   Ok(new GenerateEmployeeNumberResDTO
                   {
                       EmployeeId = userId,
                       //  EmployeeNumber = result.EmployeeNumber,
                       Message = "Employee number generated and assigned successfully."
                   });
                   

        }

        [Authorize(Policy = "AdminOrManagerOrHR")]
        [HttpPatch("AssigningPositionToEmployee", Name = "AssigningPositionToEmployee")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<OkObjectResult>> AssigningPositionToEmployee(AssigningPositionToEmployeeDTO positionEmpDto)
        {
            if (positionEmpDto.EmployeeId < 0 | positionEmpDto.PositionId < 0)
            {
                return BadRequest("Invalid Input");
            }

            bool user = await _userService.AssigningPositionToEmployee(positionEmpDto);

            return user == true ? Ok($"Position has assigned to user Id: {positionEmpDto.EmployeeId}") :
                Ok($"Position failed to assign to user ");

        }



        [Authorize(Policy = "AdminOrManagerOrHR")]
        [HttpPatch("AssigningManagertoempolyee", Name = "AssigningManagertoempolyee")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<OkObjectResult>> AssigningManagertoempolyee(AssigningManagertoempolyeeDTO mangerEmpDto)
        {
            if (mangerEmpDto.EmployeeId < 0 | mangerEmpDto.ManagerId  < 0)
            {
                return BadRequest("Invalid Input");
            }

            bool user = await _userService.AssigningManagertoempolyee(mangerEmpDto);

            return user == true ? Ok($"Manager  has assigned to employee Id : {mangerEmpDto.EmployeeId}") :
                Ok($"Manager failed to assign to user Id ");

        }

    }
}
