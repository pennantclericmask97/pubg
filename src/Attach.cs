using System.Diagnostics;

namespace PUBGCheat.Loader;

internal static class Attach
{
    private const string Process = "pubg";

    internal static bool Probe() => Process.GetProcessesByName(Process).Length > 0;
    internal static void Hold() { /* overlay host loop lives here */ }
}
