using FreelanceApp.DBO;
using FreelanceApp.Repositories.Interface;

namespace FreelanceApp.Repositories.Implementation
{
    public class UserRepository : IUserRepository
    {
        public bool AddUser(User user)
        {
            throw new NotImplementedException();
        }

        public bool CheckEmailExists(string email)
        {
            throw new NotImplementedException();
        }

        public bool CheckPhoneNumberExists(string phoneNumber)
        {
            throw new NotImplementedException();
        }

        public bool CheckUserNameExists(string userName)
        {
            throw new NotImplementedException();
        }
    }
}
