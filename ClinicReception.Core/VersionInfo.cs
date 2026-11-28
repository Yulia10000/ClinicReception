using System.Reflection;

namespace ClinicReception.Core;

public static class VersionInfo
{
    public static string Current()
    {
        Assembly assembly = typeof(VersionInfo).Assembly;
        AssemblyInformationalVersionAttribute? attribute =
            assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>();

        string version = attribute?.InformationalVersion ?? "0.0.0";
        int plusIndex = version.IndexOf('+');

        return plusIndex < 0 ? version : version[..plusIndex];
    }
}
