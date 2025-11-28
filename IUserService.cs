namespace OperatingSystemSimulator.UserSystem
{
    public interface IUserService
    {
        IReadOnlyList<User> GetAllUsers();
        User GetUser(string username);
        bool UsernameExists(string username);

        User Register(string username, string password, UserRole role = UserRole.Standard);
        bool DeleteUser(string username);
        bool ChangePassword(string username, string newPassword);

        bool Authenticate(string username, string password);
        bool Login(string username, string password);
        void Logout();

        User CurrentUser { get; }
    }
}
