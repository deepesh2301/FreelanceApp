using FreelanceApp.DBO;

namespace FreelanceApp.Repositories.Interface
{
    public interface IUserRepository
    {
        bool CheckUserNameExists(string userName);

        bool CheckEmailExists(string email);

        bool CheckPhoneNumberExists(string phoneNumber);

        bool AddUser(User user);
    }
}
