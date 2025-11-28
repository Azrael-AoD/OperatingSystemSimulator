using OperatingSystemSimulator.ProcessManager;
using OperatingSystemSimulator.FileSystem;
using OperatingSystemSimulator.UserSystem;

namespace OperatingSystemSimulator.Shell
{
    //parses user commands, calls the commands and prints output.
    public sealed class ShellService
    {
        private readonly ProcessManagerService processManager;
        private readonly IFileSystem fileSystem;
        private readonly IUserService users;
        private readonly Func<DateTime> getSystemClock;

        public ShellService(
            ProcessManagerService processManager,
            IFileSystem fileSystem,
            IUserService users,
            Func<DateTime> getSystemClock)
        {
            this.processManager = processManager;
            this.fileSystem = fileSystem;
            this.users = users;
            this.getSystemClock = getSystemClock;
        }

        //parse a single command line and execute it
        public bool HandleCommand(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return true;

            var parts = input.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            var cmd = parts[0].ToLowerInvariant();
            var arg = parts.Length > 1 ? parts[1] : string.Empty;

            switch (cmd)
            {
                case "help": PrintHelp(); break;
                case "ps": ShowProcesses(); break;
                case "start": StartProcess(arg); break;
                case "kill": KillProcess(arg); break;
                case "setstate": SetProcessState(arg); break;
                case "cleanup": CleanupProcesses(); break;
                case "time": ShowTime(); break;

                case "ls": ListFiles(arg); break;
                case "mkdir": MakeDirectory(arg); break;
                case "touch": TouchFileCommand(arg); break;
                case "writefile": WriteFileDirect(arg); break;
                case "cat": CatFile(arg); break;

                case "users": ListUsers(); break;
                case "adduser": AddUser(arg); break;
                case "su": SwitchUser(arg); break;
                case "whoami": WhoAmI(); break;

                case "exit":
                    return false;

                default:
                    Console.WriteLine($"Unknown command '{cmd}'. Type 'help' for list of commands.");
                    break;
            }

            return true;
        }

        private void PrintHelp()
        {
            Console.WriteLine("Available commands:");
            Console.WriteLine("  help                 - show this help");
            Console.WriteLine("  ps                   - list processes");
            Console.WriteLine("  start <name>         - create a new process by name");
            Console.WriteLine("  kill <pid>           - terminate process with given pid");
            Console.WriteLine("  setstate <pid> <running|ready|blocked>");
            Console.WriteLine("                       - manually change a process state");
            Console.WriteLine("  cleanup              - remove all terminated processes from table");
            Console.WriteLine("  time                 - show system clock");
            Console.WriteLine("  ls [folder]          - list files");
            Console.WriteLine("  mkdir <folder>       - create a new folder");
            Console.WriteLine("  touch <path>         - create empty file or update timestamp");
            Console.WriteLine("  writefile <path>     - write text into a file (overwrites)");
            Console.WriteLine("  cat <path>           - display file contents");
            Console.WriteLine("  users                - list users and roles");
            Console.WriteLine("  adduser <username>   - create a new user (asks for password & role)");
            Console.WriteLine("  su <username>        - switch user (asks password)");
            Console.WriteLine("  whoami               - show current user");
            Console.WriteLine("  exit                 - quit simulator");
        }

        private void ShowProcesses()
        {
            var procs = processManager.GetAllProcesses()
                .OrderBy(p => p.Pid)
                .ToList();

            Console.WriteLine("PID   State       Type       Name");
            foreach (var p in procs)
            {
                Console.WriteLine($"{p.Pid,3}   {p.State,-10} {p.Type,-10} {p.Name}");
            }
        }

        private void StartProcess(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Usage: start <name>");
                return;
            }

            var proc = processManager.CreateProcess(name.Trim());
            Console.WriteLine($"Started process: pid={proc.Pid}, name={proc.Name}, type={proc.Type}");
        }

        private void KillProcess(string arg)
        {
            if (!int.TryParse(arg, out int pid))
            {
                Console.WriteLine("Usage: kill <pid>");
                return;
            }

            if (!processManager.KillProcess(pid))
            {
                Console.WriteLine($"Process pid={pid} not found.");
            }
            else
            {
                Console.WriteLine($"Killed process pid={pid}");
            }
        }

        private void SetProcessState(string arg)
        {
            if (string.IsNullOrWhiteSpace(arg))
            {
                Console.WriteLine("Usage: setstate <pid> <running|ready|blocked>");
                return;
            }

            var parts = arg.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2)
            {
                Console.WriteLine("Usage: setstate <pid> <running|ready|blocked>");
                return;
            }

            if (!int.TryParse(parts[0], out int pid))
            {
                Console.WriteLine("Invalid pid.");
                return;
            }

            string stateName = parts[1].ToLowerInvariant();
            ProcessState newState;

            switch (stateName)
            {
                case "running": newState = ProcessState.Running; break;
                case "ready": newState = ProcessState.Ready; break;
                case "blocked": newState = ProcessState.Blocked; break;
                default:
                    Console.WriteLine("Unknown state. Must be running, ready, or blocked.");
                    return;
            }

            var proc = processManager.GetProcess(pid);
            if (proc == null)
            {
                Console.WriteLine($"Process pid={pid} not found.");
                return;
            }

            if (proc.State == ProcessState.Terminated)
            {
                Console.WriteLine("Cannot change state of a terminated process.");
                return;
            }

            switch (newState)
            {
                case ProcessState.Running:
                    if (proc is ProcessBase pb)
                        pb.SetRunning();
                    else
                        Console.WriteLine("Cannot set Running on this process type.");
                    break;
                case ProcessState.Ready:
                    proc.Resume();
                    break;
                case ProcessState.Blocked:
                    proc.Block();
                    break;
            }

            Console.WriteLine($"pid={pid} state changed to {proc.State}");
        }

        private void CleanupProcesses()
        {
            var all = processManager.GetAllProcesses();
            int removed = 0;

            foreach (var p in all)
            {
                if (p.State == ProcessState.Terminated &&
                    processManager.RemoveProcess(p.Pid))
                {
                    removed++;
                }
            }

            Console.WriteLine(removed == 0
                ? "No terminated processes to clean."
                : $"Removed {removed} terminated processes.");
        }

        private void ShowTime()
        {
            var now = getSystemClock();
            Console.WriteLine($"System time: {now:HH:mm:ss}");
        }


        private void ListFiles(string folder)
        {
            var files = string.IsNullOrWhiteSpace(folder)
                ? fileSystem.ListFiles()
                : fileSystem.ListFiles(folder);

            if (files.Count == 0)
            {
                Console.WriteLine("(no files)");
                return;
            }

            Console.WriteLine("Path                         Size  Dir  Modified");
            foreach (var f in files)
            {
                var dirFlag = f.IsDirectory ? "Y" : "N";
                Console.WriteLine($"{f.Path,-28} {f.Size,5}  {dirFlag,3}  {f.ModifiedAt}");
            }
        }

        private void MakeDirectory(string arg)
        {
            if (string.IsNullOrWhiteSpace(arg))
            {
                Console.WriteLine("Usage: mkdir <folder>");
                return;
            }

            string folder = arg.Trim();

            try
            {
                fileSystem.CreateFolder(folder);
                Console.WriteLine($"Folder created: {folder}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"mkdir: {ex.Message}");
            }
        }

        private void TouchFileCommand(string arg)
        {
            if (string.IsNullOrWhiteSpace(arg))
            {
                Console.WriteLine("Usage: touch <path>");
                return;
            }

            string path = arg.Trim();

            try
            {
                fileSystem.TouchFile(path);
                Console.WriteLine($"File touched: {path}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"touch: {ex.Message}");
            }
        }

        private void WriteFileDirect(string arg)
        {
            if (string.IsNullOrWhiteSpace(arg))
            {
                Console.WriteLine("Usage: writefile <path>");
                return;
            }

            string path = arg.Trim();

            Console.WriteLine("Enter text. Finish with an empty line.");

            var lines = new List<string>();
            while (true)
            {
                var line = Console.ReadLine();
                if (string.IsNullOrEmpty(line))
                    break;
                lines.Add(line);
            }

            string content = string.Join(Environment.NewLine, lines);

            try
            {
                fileSystem.WriteAllText(path, content);
                Console.WriteLine($"File written: {path}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"writefile: {ex.Message}");
            }
        }

        private void CatFile(string arg)
        {
            if (string.IsNullOrWhiteSpace(arg))
            {
                Console.WriteLine("Usage: cat <path>");
                return;
            }

            string path = arg.Trim();

            try
            {
                string text = fileSystem.ReadAllText(path);
                Console.WriteLine(text);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"cat: {ex.Message}");
            }
        }

        private void ListUsers()
        {
            var all = users.GetAllUsers();

            if (all.Count == 0)
            {
                Console.WriteLine("(no users)");
                return;
            }

            Console.WriteLine("Users:");
            foreach (var u in all)
            {
                var mark = users.CurrentUser != null && users.CurrentUser.Id == u.Id ? "*" : " ";
                Console.WriteLine($" {mark} {u.Username} (id={u.Id}, role={u.Role})");
            }
        }

        private void AddUser(string arg)
        {
            if (string.IsNullOrWhiteSpace(arg))
            {
                Console.WriteLine("Usage: adduser <username>");
                return;
            }

            string username = arg.Trim();

            if (users.UsernameExists(username))
            {
                Console.WriteLine($"User '{username}' already exists.");
                return;
            }

            Console.Write($"Enter password for {username}: ");
            string password = ReadPasswordHidden();

            Console.Write("Confirm password: ");
            string confirm = ReadPasswordHidden();

            if (password != confirm)
            {
                Console.WriteLine("Passwords do not match.");
                return;
            }

            Console.Write("Role (standard/power/admin): ");
            string roleInput = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

            UserRole role = roleInput switch
            {
                "standard" => UserRole.Standard,
                "power" or "poweruser" => UserRole.PowerUser,
                "admin" or "administrator" => UserRole.Admin,
                _ => UserRole.Standard
            };

            try
            {
                var newUser = users.Register(username, password, role);
                Console.WriteLine($"User created: {newUser.Username} (role={newUser.Role})");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to create user: {ex.Message}");
            }
        }

        private void SwitchUser(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                Console.WriteLine("Usage: su <username>");
                return;
            }

            var u = users.GetUser(username.Trim());
            if (u == null)
            {
                Console.WriteLine($"User '{username}' not found.");
                return;
            }

            Console.Write($"Password for {username}: ");
            string pwd = ReadPasswordHidden();

            if (!users.Login(username.Trim(), pwd))
            {
                Console.WriteLine("Authentication failed.");
                return;
            }

            Console.WriteLine($"Switched user to '{username}'.");
        }

        private void WhoAmI()
        {
            var u = users.CurrentUser;
            if (u == null)
            {
                Console.WriteLine("(not logged in)");
                return;
            }

            Console.WriteLine($"{u.Username} (id={u.Id}, role={u.Role})");
        }

        private static string ReadPasswordHidden()
        {
            var pwd = string.Empty;

            while (true)
            {
                var key = Console.ReadKey(intercept: true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (pwd.Length > 0)
                    {
                        pwd = pwd[..^1];
                        Console.Write("\b \b");
                    }
                }
                else
                {
                    pwd += key.KeyChar;
                    Console.Write('*');
                }
            }

            return pwd;
        }
    }
}
