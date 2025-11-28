namespace OperatingSystemSimulator.UserSystem
{
    public sealed class UserManagerService : IUserService
    {
        private readonly List<User> users = new();
        private int nextId = 1;

        //tracks the active user in the current session.
        public User CurrentUser { get; private set; }

        public UserManagerService()
        {
            // default admin user
            var root = Register("root", "root", UserRole.Admin);
            CurrentUser = root;
        }

        public IReadOnlyList<User> GetAllUsers() => users.ToList();

        public User GetUser(string username)
        {
            return users.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public bool UsernameExists(string username) => GetUser(username) != null;

        public User Register(string username, string password, UserRole role = UserRole.Standard)
        {
            if (UsernameExists(username))
                throw new InvalidOperationException("Username already exists.");

            //assign a new id and hash the password before storing it.
            var user = new User
            {
                Id = nextId++,
                Username = username,
                PasswordHash = PasswordHasher.Hash(password),
                Role = role
            };

            users.Add(user);
            return user;
        }

        public bool DeleteUser(string username)
        {
            var user = GetUser(username);
            if (user == null) return false;

            if (user.Role == UserRole.Admin) return false; // don't delete admins
            if (CurrentUser != null && CurrentUser.Id == user.Id) return false; // can't delete yourself

            return users.Remove(user);
        }

        public bool ChangePassword(string username, string newPassword)
        {
            var user = GetUser(username);
            if (user == null) return false;

            user.PasswordHash = PasswordHasher.Hash(newPassword);
            return true;
        }

        public bool Authenticate(string username, string password)
        {
            var user = GetUser(username);
            if (user == null) return false;

            return PasswordHasher.Verify(password, user.PasswordHash);
        }

        public bool Login(string username, string password)
        {
            if (!Authenticate(username, password))
                return false;

            CurrentUser = GetUser(username);
            return true;
        }

        public void Logout()
        {
            CurrentUser = null;
        }
    }
}
