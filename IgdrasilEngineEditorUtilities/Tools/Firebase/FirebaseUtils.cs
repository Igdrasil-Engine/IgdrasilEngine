using System.Security.Authentication;
using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Auth.Repository;
using Firebase.Auth.Requests;
using Firebase.Database;
using Firebase.Storage;

namespace IgdrasilEngineEditorUtilities.Tools.Firebase;

public static class FirebaseUtils
{
    private static FirebaseAuthClient Auth;

    public static void Initialize(FirebaseAuthProvider[] providers, string apiKey, string authDomain, string databaseUrl, string bucket)
    { 
        var userRepo =  @$"{Directory.GetCurrentDirectory()}\user\";
        Directory.CreateDirectory(userRepo);
        Auth = new FirebaseAuthClient(new FirebaseAuthConfig
        {
            ApiKey = apiKey,
            AuthDomain = authDomain,
            Providers = providers,
            UserRepository = new FileUserRepository(userRepo)
        });
        Storage = new FirebaseStorage(bucket, new FirebaseStorageOptions
        {
            AuthTokenAsyncFactory = () => User.GetIdTokenAsync()
        });
        
        Database = new FirebaseClient(databaseUrl, new FirebaseOptions
        {
            AuthTokenAsyncFactory = () => User.GetIdTokenAsync()
        });
    }
    
    // Auth
    public static async Task SignUpWithEmailAndPassword(string email, string password)
    {
        var credentials = await Auth.CreateUserWithEmailAndPasswordAsync(email, password);
        if (credentials == null) throw new AuthenticationException("Sign Up failed!");
        await InitFirestore(credentials);
    }
    public static async Task LogInWithEmailAndPassword(string email, string password)
    {
        var credentials = await Auth.SignInWithEmailAndPasswordAsync(email, password);
        if (credentials == null) throw new AuthenticationException("Invalid email or password!");
        await InitFirestore(credentials);
    }
    public static async Task LogInWithRedirect(FirebaseProviderType provider, SignInRedirectDelegate redirectDelegate)
    {
        var credentials = await Auth.SignInWithRedirectAsync(provider, redirectDelegate); 
        if (credentials == null) throw new AuthenticationException("Invalid credentials!");
        await InitFirestore(credentials);
    }
    public static async Task LogInWithCredential(AuthCredential credential)
    {
        var credentials = await Auth.SignInWithCredentialAsync(credential); 
        if (credentials == null) throw new AuthenticationException("Invalid credentials!");
        await InitFirestore(credentials);
    }
    public static async void ResetPassword(string email) => await Auth.ResetEmailPasswordAsync(email);
    public static void SignOut() => Auth.SignOut();

    private static async Task InitFirestore(UserCredential credential)
    {
        // var callCredentials = CallCredentials.FromInterceptor(async (_, metadata) =>
        // {
        //     metadata.Clear();
        //     metadata.Add("authorization", $"Bearer {await credential.User.GetIdTokenAsync()}");
        // });
        // var grpcChannel = GrpcChannel.ForAddress("https://firestore.googleapis.com", new GrpcChannelOptions
        // {
        //     Credentials = ChannelCredentials.Create(new SslCredentials(), callCredentials)
        // });
        // var grcpClient = new Firestore.FirestoreClient(grpcChannel);
        // var firestoreClient = new FirestoreClientImpl(grcpClient, FirestoreSettings.GetDefault(), null);
        //
        // Database = await FirestoreDb.CreateAsync("igdrasilengine", firestoreClient);
    }

    public static User User => Auth.User;
    
    // Database
    // public static FirestoreDb Database { get; private set; }
    public static FirebaseClient Database { get; private set; }
    
    // Storage
    public static FirebaseStorage Storage { get; private set; }
}