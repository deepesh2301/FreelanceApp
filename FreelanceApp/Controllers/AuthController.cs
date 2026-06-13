using FreelanceApp.DTO;
using FreelanceApp.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
   

        [HttpGet("getRoles")]
        public Task<List<string>> getAllRoles()
        {
            throw new NotImplementedException();

        }

        [HttpPost("isAvailableUserName")]
        public Task<StatusResponse> checkUserNameUnique(string UserName)
        {
            throw new NotImplementedException();

        }

        [HttpPost("sendEmailOtp")]
        public Task<StatusResponse> sendOtpOnEmail(string Email)
        {
            throw new NotImplementedException();
        }

        [HttpPost("validateEmailOtp")]
        public Task<StatusResponse> validateEmail(ValidateRequest request)
        {
            throw new NotImplementedException();
        }


        [HttpPost("sendPhoneNumberOtp")]
        public Task<StatusResponse> sendOtpOnPhoneNumber(string PhoneNumber)
        {
            throw new NotImplementedException();
        }

        [HttpPost("validatePhoneNumberOtp")]
        public Task<StatusResponse> validatePhoneNumber(ValidateRequest request)
        {
            throw new NotImplementedException();
        }

        [HttpPost("signUp")]
        public Task<List<string>> addUser(UserDTO userDTO)
        {
            throw new NotImplementedException();
        }

    }
}
