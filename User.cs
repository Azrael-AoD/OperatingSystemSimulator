namespace OperatingSystemSimulator.UserSystem
{
    //user record used by the user manager and the shell.
    public sealed class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";

        //privilege level for shell commands.
        public UserRole Role { get; set; } = UserRole.Standard;

        public override string ToString()
        {
            return $"{Username} (id={Id}, role={Role})";
        }
    }
}
