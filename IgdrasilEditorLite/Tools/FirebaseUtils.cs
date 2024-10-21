using System.IO;
using System.Security.Authentication;
using Firebase.Auth;
using Firebase.Auth.Providers;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Download;
using Google.Apis.Upload;
using Google.Cloud.Firestore;
using Google.Cloud.Firestore.V1;
using Google.Cloud.Storage.V1;

namespace IgdrasilEditorLite.Tools;

public static class FirebaseUtils
{
    private const string ApiKey = "AIzaSyBfZ3x3jURzEvfixidFr1bIPhxPNh6sgR8";
    private const string Bucket = "gs://igdrasilengine.appspot.com";
    private static readonly FirebaseAuthClient Auth;

    static FirebaseUtils()
    {
        var info = Application.GetResourceStream(new Uri("pack://application:,,,/Assets/igdrasilengine-76f8691ebba6.json"));
        var credential = GoogleCredential.FromStream(info?.Stream);
        var client = new FirestoreClientBuilder {
            GoogleCredential = credential
        }.Build();
        Database = FirestoreDb.Create("igdrasilengine", client);
        Storage = StorageClient.Create(credential);
        
        var githubProvider = new GithubProvider();
        Auth = new FirebaseAuthClient(new FirebaseAuthConfig
        {
            ApiKey = ApiKey,
            AuthDomain = "igdrasilengine.firebaseapp.com",
            Providers = [
                new EmailProvider(), 
                githubProvider
            ]
        });
    }
    
    // Auth
    public static async Task SignUp(string email, string password)
    {
        var userCredentials = await Auth.CreateUserWithEmailAndPasswordAsync(email, password);
        if (userCredentials == null) throw new AuthenticationException("Sign Up failed!");
    }
    public static async Task LogInByEmail(string email, string password)
    {
        var userCredentials = await Auth.SignInWithEmailAndPasswordAsync(email, password);
        if (userCredentials == null) throw new AuthenticationException("Invalid email or password!");
    }
    public static async Task LogInByGithub(SignInRedirectDelegate redirectDelegate)
    {
        var userCredentials = await Auth.SignInWithRedirectAsync(FirebaseProviderType.Github, redirectDelegate); 
        if (userCredentials == null) throw new AuthenticationException("Invalid credentials!");
    }
    public static async Task ChangePassword(string password)
    {
        if (Auth.User == null) 
            throw new AuthenticationException("User not logged in!");
        await Auth.User.ChangePasswordAsync(password);
    }
    public static async void ResetPassword(string email) => await Auth.ResetEmailPasswordAsync(email);
    public static void SignOut() => Auth.SignOut();

    public static User User => Auth.User;
    
    // Firestore
    public static FirestoreDb Database { get; private set; }
    
    // Storage
    public static StorageClient Storage { get; private set; }
    
    /// <summary>
    /// Uploads the data for an object in storage asynchronously, from a specified stream.
    /// </summary>
    /// <param name="filepath">The filepath of the object within the bucket. Must not be null.</param>
    /// <param name="contentType">The content type of the object. This should be a MIME type
    /// such as "text/html" or "application/octet-stream". May be null.</param>
    /// <param name="source">The stream to read the data from. Must not be null.</param>
    /// <param name="options">Additional options for the upload. May be null, in which case appropriate
    /// defaults will be used.</param>
    /// <param name="progress">Progress reporter for the upload. May be null.</param>
    public static async Task UploadFileAsync(string filepath, string contentType, Stream source, UploadObjectOptions options = null,
        IProgress<IUploadProgress> progress = null) => 
        await Storage.UploadObjectAsync(Bucket, filepath, contentType, source, options, default, progress);
    
    /// <summary>
    /// Downloads the data for an object from storage asynchronously, into a specified stream.
    /// </summary>
    /// <param name="filepath">The filepath of the object within the bucket. Must not be null.</param>
    /// <param name="options">Additional options for the download. May be null, in which case appropriate
    /// defaults will be used.</param>
    /// <param name="progress">Progress reporter for the download. May be null.</param>
    public static async Task<Stream> DownloadFileAsync(string filepath, DownloadObjectOptions options = null,
        IProgress<IDownloadProgress> progress = null)
    {
        var stream = new MemoryStream();
        await Storage.DownloadObjectAsync(Bucket, filepath, stream, options, default, progress);
        return stream;
    }
}