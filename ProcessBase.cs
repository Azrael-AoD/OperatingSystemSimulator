namespace OperatingSystemSimulator.ProcessManager
{
    public abstract class ProcessBase : IProcess
    {
        public int Pid { get; }
        public string Name { get; }
        public ProcessType Type { get; }
        public ProcessState State { get; protected set; }

        protected ProcessBase(int pid, string name, ProcessType type)
        {
            Pid = pid;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Type = type;

            //new processes start as "Ready" by default
            State = ProcessState.Ready;
        }

        public void Kill()
        {
            State = ProcessState.Terminated;
        }

        public void Block()
        {
            if (State != ProcessState.Terminated)
                State = ProcessState.Blocked;
        }

        public void Resume()
        {
            if (State != ProcessState.Terminated)
                State = ProcessState.Ready;
        }

        public void SetRunning()
        {
            if (State != ProcessState.Terminated)
                State = ProcessState.Running;
        }

        public override string ToString()
        {
            return $"[{Pid}] {Name} ({Type}) - {State}";
        }
    }
}
