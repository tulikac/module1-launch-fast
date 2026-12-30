using System.Reflection;

namespace Caldova.PartnerPortal.Services;

/// <summary>
/// Surfaces where and what is running, so the demo can show slots, deployments and scale-out on screen.
/// </summary>
public sealed class RuntimeInfo
{
    public RuntimeInfo(IConfiguration configuration, IWebHostEnvironment environment)
    {
        var siteName = Environment.GetEnvironmentVariable("WEBSITE_SITE_NAME");
        IsAzure = !string.IsNullOrEmpty(siteName);

        // PORTAL_ENVIRONMENT_LABEL should be a slot (sticky) setting, e.g. "Production" and "Staging".
        EnvironmentLabel = configuration["PORTAL_ENVIRONMENT_LABEL"]
            ?? (IsAzure ? "Production" : environment.EnvironmentName);

        var instanceId = Environment.GetEnvironmentVariable("WEBSITE_INSTANCE_ID");
        InstanceId = string.IsNullOrEmpty(instanceId) ? Environment.MachineName : instanceId[..Math.Min(8, instanceId.Length)];

        var assembly = Assembly.GetExecutingAssembly();
        var informational = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "1.0.0";
        var plus = informational.IndexOf('+');
        Version = plus >= 0 ? informational[..plus] : informational;

        // The .NET SDK appends the git commit (SourceRevisionId) to the informational version when built from a repo.
        var commit = configuration["APP_COMMIT_SHA"] ?? (plus >= 0 ? informational[(plus + 1)..] : null);
        Commit = string.IsNullOrEmpty(commit) ? "local" : commit[..Math.Min(7, commit.Length)];

        BuiltAt = File.GetLastWriteTimeUtc(assembly.Location);
        OperatingSystem = System.Runtime.InteropServices.RuntimeInformation.OSDescription;
        Framework = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription;
        HostName = Environment.GetEnvironmentVariable("WEBSITE_HOSTNAME") ?? "localhost";
    }

    public bool IsAzure { get; }
    public string EnvironmentLabel { get; }
    public bool IsStaging => EnvironmentLabel.Contains("staging", StringComparison.OrdinalIgnoreCase);
    public string InstanceId { get; }
    public string Version { get; }
    public string Commit { get; }
    public DateTime BuiltAt { get; }
    public string OperatingSystem { get; }
    public string Framework { get; }
    public string HostName { get; }
}
