using IgdrasilEngine.Editor.Build.Graph;

namespace IgdrasilEngine.Editor.Build.Nodes;

public sealed class BuildProjectNode : BuildNode
{
    public BuildProjectNode() : base("build-project")
    {
    }

    public override async Task ExecuteAsync(
        BuildContext context,
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var request = context.Request;

        ValidateRequest(request);
        Directory.CreateDirectory(request.StagingDirectory);

        var arguments = new List<string>
        {
            request.RuntimeIdentifier is null ? "build" : "publish",
            request.TargetProjectPath,
            "-c", request.Configuration,
            "-o", request.StagingDirectory,
            "-p:CopyLocalLockFileAssemblies=true"
        };
        if (request.RuntimeIdentifier is not null)
            arguments.AddRange(["-r", request.RuntimeIdentifier, "--self-contained", "false", "-p:UseAppHost=false"]);

        await ProcessRunner.RunAsync(
            "dotnet",
            arguments,
            request.ProjectRoot,
            progress,
            cancellationToken);

        context.SetArtifact("staging-directory", request.StagingDirectory);
        context.SetArtifact("entry-assembly-name", Path.GetFileNameWithoutExtension(request.TargetProjectPath));
    }

    private static void ValidateRequest(ProjectBuildRequest request)
    {
        if (!File.Exists(request.TargetProjectPath))
            throw new FileNotFoundException("Target project was not found.", request.TargetProjectPath);

        if (!Directory.Exists(request.ProjectRoot))
            throw new DirectoryNotFoundException($"Project root was not found: {request.ProjectRoot}");
    }
}
