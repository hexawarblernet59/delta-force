using System.Diagnostics;

namespace DeltaForceCheat.Loader;

internal static class Attach
{
    private const string Process = "delta";

    internal static bool Probe() => Process.GetProcessesByName(Process).Length > 0;
    internal static void Hold() { /* overlay host loop lives here */ }
}
