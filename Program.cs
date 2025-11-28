using OperatingSystemSimulator.ProcessManager;
using OperatingSystemSimulator.FileSystem;
using OperatingSystemSimulator.UserSystem;
using OperatingSystemSimulator.Shell;

namespace OperatingSystemSimulator
{
    internal class Program
    {
        static void Main()
        {
            //core services that the rest of the OS is built on.
            var processManager = new ProcessManagerService();
            var fileSystem = new InMemoryFileSystem();
            var userService = new UserManagerService();

            //create a simple system process so the process list isn't empty.
            processManager.CreateProcess("init", ProcessType.System);

            //the shell ties together processes, users, files and commands.
            var shell = new ShellService(
                processManager,
                fileSystem,
                userService,
                () => DateTime.Now
            );

            Console.WriteLine("OS Simulator started.");
            Console.WriteLine("Type 'help' for available commands.\n");

            //main loop - read commands, pass them to the shell, repeat.
            bool running = true;
            while (running)
            {
                var currentUser = userService.CurrentUser?.Username ?? "unknown";

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($"{currentUser}@sim-os> ");
                Console.ResetColor();

                var input = Console.ReadLine();
                if (input == null)
                    break;

                running = shell.HandleCommand(input);
            }

            Console.WriteLine("Simulator stopped. Press any key to exit.");
            Console.ReadKey();
        }
    }
}
