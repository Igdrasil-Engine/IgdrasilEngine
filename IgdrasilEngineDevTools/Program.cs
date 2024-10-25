using System.Globalization;
using System.IO.Compression;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using CommandLine;
using Firebase.Auth;
using Firebase.Database.Query;
using Firebase.Storage;
using FirebaseAdmin;
using FirebaseAdmin.Auth;
using Google.Apis.Auth.OAuth2;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngineEditorUtilities.Tools.Engine;
using IgdrasilEngineEditorUtilities.Tools.Firebase;
using IgdrasilEngineEditorUtilities.Tools.Firebase.CustomToken;


namespace IgdrasilEngineDevTools;

public static class IgdrasilEngineDevTools
{
    [Verb("user_list", HelpText = "Lists all users")]
    private class UsersOptions {
        [Option('c', "credential", Required = true, HelpText = "File with credentials")]
        public string CredentialFile { get; set; }
        
        [Option('t', "token", Required = false, HelpText = "Page Token", Default = null)]
        public string? Token { get; set; }
        
        [Option('s', "size", Required = false, HelpText = "Size of query batch", Default = 10)]
        public int Count { get; set; }
        
        [Option('f', "format", Required = false, HelpText = "Display format", Default = "{Uid} {Email}")]
        public string Format { get; set; }
    }
    
    [Verb("give_license", HelpText = "Give license to user")]
    private class LicenseOptions {
        [Option('c', "credential", Required = true, HelpText = "File with credentials")]
        public string CredentialFile { get; set; }
        
        [Option('u', "uid", Required = true, HelpText = "User Uid")]
        public string Uid { get; set; }
        
        [Option('t', "type", Required = true, HelpText = "License Type")]
        public string Type { get; set; }
        
        [Option('e', "expires", Required = false, HelpText = "License Type", Default = 30.5)]
        public double ExpiresAfter { get; set; }
    }
    
    [Verb("add_version", HelpText = "Add version to server")]
    private class AddVersionOptions {
        [Option('c', "credential", Required = true, HelpText = "File with credentials")]
        public string CredentialFile { get; set; }
        
        [Option('d', "dir", Required = true, HelpText = "Directory with version package files")]
        public string Directory { get; set; }
    }
    [Verb("remove_version", HelpText = "Remove version from server")]
    private class RemoveVersionOptions {
        [Option('c', "credential", Required = true, HelpText = "File with credentials")]
        public string CredentialFile { get; set; }
        
        [Option('n', "name", Required = false, HelpText = "Name pattern of version to delete")]
        public string? NamePattern { get; set; }
        [Option('v', "version", Required = false, HelpText = "Version tag pattern of version to delete")]
        public string? VersionPattern { get; set; }
        [Option('t', "tag", Required = false, HelpText = "Tag pattern of version to delete")]
        public string? TagPattern { get; set; }
    }
    [Verb("version_list", HelpText = "Lists all versions")]
    private class ListVersionOptions {
        [Option('c', "credential", Required = true, HelpText = "File with credentials")]
        public string CredentialFile { get; set; }
        
        [Option('f', "format", Required = false, HelpText = "Display format", Default = "{Version} - {Name} ({Tag})")]
        public string Format { get; set; }
    }

    private const string ServerPackageFormat = ".pkg";
    private const string ApiKey = "AIzaSyBfZ3x3jURzEvfixidFr1bIPhxPNh6sgR8";
    private const string AuthDomain = "igdrasilengine.firebaseapp.com";
    private const string BucketDomain = "igdrasilengine.appspot.com";
    private const string DatabaseDomain = "https://igdrasilengine-default-rtdb.firebaseio.com";
    
    private static async Task<int> Main(string[] args)
    {
        return await Parser.Default.ParseArguments<UsersOptions, LicenseOptions, AddVersionOptions, RemoveVersionOptions, ListVersionOptions>(args)
            .MapResult(
                (UsersOptions opts) => UserList(opts),
                (LicenseOptions opts) => GiveLicense(opts),
                (AddVersionOptions opts) => AddVersion(opts),
                (RemoveVersionOptions opts) => RemoveVersion(opts),
                (ListVersionOptions opts) => VersionList(opts),
                HandleParseError);
    }

    private static async Task<int> UserList(UsersOptions opts)
    {
        await LogInWithServiceCredentials(opts.CredentialFile);
        var page = await FirebaseAuth.DefaultInstance.ListUsersAsync(new ListUsersOptions
        {
            PageSize = opts.Count,
            PageToken = opts.Token,
        }).ReadPageAsync(opts.Count);

        Console.WriteLine("Users:");
        
        foreach (var record in page)
            Console.WriteLine(opts.Format.Format(new Dictionary<string, string> {
                {"Uid", record.Uid},
                {"Email", record.Email},
                {"DisplayName", record.DisplayName},
                {"PhoneNumber", record.PhoneNumber},
                {"PhotoUrl", record.PhotoUrl},
                {"PasswordHash", record.PasswordHash},
                {"PasswordSalt", record.PasswordSalt},
                {"ProviderId", record.ProviderId},
                {"TenantId", record.TenantId},
                {"Disabled", record.Disabled.ToString()},
                {"EmailVerified", record.EmailVerified.ToString()},
                {"CreationTimestamp", record.UserMetaData.CreationTimestamp.HasValue ? record.UserMetaData.CreationTimestamp.Value.ToString(CultureInfo.InvariantCulture) : "Not Available" },
                {"LastRefreshTimestamp", record.UserMetaData.LastRefreshTimestamp.HasValue ? record.UserMetaData.LastRefreshTimestamp.Value.ToString(CultureInfo.InvariantCulture) : "Not Available" },
                {"LastSignInTimestamp", record.UserMetaData.LastSignInTimestamp.HasValue ? record.UserMetaData.LastSignInTimestamp.Value.ToString(CultureInfo.InvariantCulture) : "Not Available"},
                {"TokensValidAfterTimestamp", record.TokensValidAfterTimestamp.ToString(CultureInfo.InvariantCulture)}
            }, StringComparison.InvariantCultureIgnoreCase));

        Console.WriteLine($"Next Page Token: {page.NextPageToken}");
        return 0;
    }

    private static async Task<int> GiveLicense(LicenseOptions opts)
    {
        await LogInWithServiceCredentials(opts.CredentialFile);
        try
        {
            await FirebaseAuth.DefaultInstance.GetUserAsync(opts.Uid);
            
            var license = new License(opts.Type, opts.ExpiresAfter);
            await FirebaseUtils.Database.Child($"users/{opts.Uid}/licenses/{license.Verifier()}")
                .PutAsync(license);
            Console.WriteLine($"License {license.Id} created!");
            return 0;
        } 
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return -1;
        }
    }

    private static async Task<int> AddVersion(AddVersionOptions opts)
    {
        if (!Directory.Exists(opts.Directory))
        {
            Console.WriteLine("Path does not exist!");
            return -1;
        }

        var versions = Directory.GetFiles(opts.Directory, "version.json", SearchOption.AllDirectories);
        switch (versions.Length)
        {
            case 0:
                Console.WriteLine("Version description not found!");
                return -2;
            case > 1:
                Console.WriteLine("More than one version description found!");
                return -3;
        }
        var data = JsonUtils.Deserialize<EngineVersionData>(await File.ReadAllTextAsync(versions[0]));
        if (data == null)
        {
            Console.WriteLine("Version description malformed!");
            return -4;
        }
        var hash = await data.VerifierAsync(opts.Directory);
        
        
        await LogInWithServiceCredentials(opts.CredentialFile);
        await FirebaseUtils.Database.Child($"versions/{hash}").PutAsync(data);
        foreach (var info in data.Packages)
            foreach (var file in info.Files)
            {
                await using var stream = new MemoryStream();
                await stream.WriteAsync(await EngineVersionData.PackedFile.ReadAsync(
                    Path.Join(opts.Directory, file.Filepath), file.Type));
                stream.Position = 0;
                
                await FirebaseUtils.Storage.Child($"versions/{hash}/{file.Filepath.Replace(".dll", ServerPackageFormat)}")
                    .PutAsync(stream, CancellationToken.None, "application/octet-stream");
            }
        Console.WriteLine($"Version {data.Name} added!");
        return 0;
    }
    private static async Task<int> RemoveVersion(RemoveVersionOptions opts)
    {
        await LogInWithServiceCredentials(opts.CredentialFile);
        var versions = await FirebaseUtils.Database.Child("versions")
            .OnceAsync<EngineVersionData>();
        
        var nameRegex = new Regex(opts.NamePattern ?? Guid.NewGuid().ToString());
        var versionRegex = new Regex(opts.VersionPattern ?? Guid.NewGuid().ToString());
        var tagRegex = new Regex(opts.TagPattern ?? Guid.NewGuid().ToString());
        
        foreach (var obj in versions)
        {
            var data = obj.Object;
            if (!nameRegex.IsMatch(data.Name) 
                && !versionRegex.IsMatch(data.Version) 
                && !tagRegex.IsMatch(data.Tag)) continue;
            
            foreach (var info in data.Packages)
            foreach (var file in info.Files)
                await FirebaseUtils.Storage.Child($"versions/{obj.Key}/{file.Filepath.Replace(".dll", ServerPackageFormat)}")
                    .DeleteAsync();
            
            await FirebaseUtils.Database.Child($"versions/{obj.Key}").DeleteAsync();
            Console.WriteLine($"Version {data.Name} removed!");
        }
        return 0;
    }

    private static async Task<int> VersionList(ListVersionOptions opts)
    {
        await LogInWithServiceCredentials(opts.CredentialFile);
        var objects = await FirebaseUtils.Database.Child("versions").OnceAsync<EngineVersionData>();
        foreach (var obj in objects) 
            Console.WriteLine(opts.Format.Format(new Dictionary<string, string> {
                {"Version", obj.Object.Version},
                {"Name", obj.Object.Name},
                {"Hash", obj.Key},
                {"Tag", obj.Object.Tag}
            }, StringComparison.InvariantCultureIgnoreCase));
        return 0;
    }
    private static Task<int> HandleParseError(IEnumerable<Error> errs)
    {
        foreach (var error in errs)
            Console.WriteLine(error.ToString());
        return Task.FromResult(-1);
    }

    
    private static async Task LogInWithServiceCredentials(string filepath)
    {
        var credential = GoogleCredential.FromFile(filepath);
        var node = JsonNode.Parse(await File.ReadAllTextAsync(filepath));
        FirebaseApp.Create(new AppOptions {
            Credential = credential,
            ProjectId = node["project_id"].GetValue<string>(),
            ServiceAccountId = node["client_email"].GetValue<string>()
        });  
        
        var token = await FirebaseAuth.DefaultInstance.CreateCustomTokenAsync("service", 
            new Dictionary<string, object> { { "admin", true }, });
        FirebaseUtils.Initialize([new CustomTokenProvider()], ApiKey, AuthDomain, DatabaseDomain, BucketDomain);
        await FirebaseUtils.LogInWithCredential(CustomTokenProvider.GetCredential(token, new UserInfo { Uid = "service" }));
    }
}