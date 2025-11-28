namespace OperatingSystemSimulator.ProcessManager
{
    //in-memory process table that can create, kill and list processes.
    public class ProcessManagerService
    {
        private readonly List<IProcess> processes = new();
        private int nextPid = 1;
        public IProcess CreateProcess(string name, ProcessType type = ProcessType.User)
        {
            var proc = new GenericProcess(nextPid++, name, type);
            processes.Add(proc);
            return proc;
        }

        //kill a process by pid. Returns false if we couldn't find it.
        public bool KillProcess(int pid)
        {
            var proc = processes.FirstOrDefault(p => p.Pid == pid);
            if (proc == null) return false;

            if (proc.State != ProcessState.Terminated)
            {
                proc.Kill();
            }
            return true;
        }

        public List<IProcess> GetAllProcesses()
        {
            return processes.ToList();
        }

        public IProcess GetProcess(int pid)
        {
            return processes.FirstOrDefault(p => p.Pid == pid);
        }

        //remove a terminated process completely from the table
        public bool RemoveProcess(int pid)
        {
            var proc = processes.FirstOrDefault(p => p.Pid == pid);
            if (proc == null) return false;
            if (proc.State != ProcessState.Terminated) return false;

            processes.Remove(proc);
            return true;
        }
    }
}
