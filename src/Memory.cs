using System.Diagnostics;

namespace UmamusumeTrainer.Trainer;

internal static class Memory
{
    internal static bool Find() => Process.GetProcessesByName("umamusume").Length > 0;
}
