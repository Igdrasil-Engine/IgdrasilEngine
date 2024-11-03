using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Auth.Requests;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngineEditorUtilities.Tools.Firebase.CustomToken;

public class CustomTokenProvider : FirebaseAuthProvider
{
    private SignInCustomToken signInCustomToken;
    
    public static AuthCredential GetCredential(string accessToken, UserInfo info)
    {
       var credential = new CustomTokenCredential
       {
           ProviderType = FirebaseProviderType.Unknown,
           Token = accessToken,
           Info = info
       };
       return credential;
    }
    
    protected override async Task<UserCredential> SignInWithCredentialAsync(AuthCredential credential)
    {
        signInCustomToken ??= new SignInCustomToken(config);
        var ctc = (CustomTokenCredential) credential;
        var firebaseCredential = await signInCustomToken.ExecuteAndParseAsync(new CustomTokenRequest
        {
            Token = ctc.Token,
            ReturnSecureToken = true
        }).ConfigureAwait(false);
        
        var info = typeof(User).GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic);
        var user = info[0].Invoke([config, ctc.Info, firebaseCredential]) as User;
        return new UserCredential(user, credential, OperationType.SignIn);
    }

    protected override async Task<UserCredential> LinkWithCredentialAsync(string idToken, AuthCredential credential)
    {
        signInCustomToken ??= new SignInCustomToken(config);
        var ctc = (CustomTokenCredential) credential;
        var firebaseCredential = await signInCustomToken.ExecuteAndParseAsync(new CustomTokenRequest
        {
            Token = ctc.Token,
            ReturnSecureToken = true
        }).ConfigureAwait(false);
        var info = typeof(User).GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic);
        var user = info[0].Invoke([config, ctc.Info, firebaseCredential]) as User;
        return new UserCredential(user, credential, OperationType.Link);
    }

    public override FirebaseProviderType ProviderType => FirebaseProviderType.Unknown;

    private class CustomTokenCredential : AuthCredential
    {
        public UserInfo Info { get; set; }
        public string Token { get; set; }
    }
}