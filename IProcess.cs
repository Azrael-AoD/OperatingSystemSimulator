namespace OperatingSystemSimulator.ProcessManager
{
    public interface IProcess
    {
        //process identifier.
        int Pid { get; }
        string Name { get; }
        ProcessType Type { get; }
        ProcessState State { get; }

        void Kill();
        void Block();
        void Resume();
        void SetRunning();
    }
}
