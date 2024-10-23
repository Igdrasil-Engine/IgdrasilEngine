using Firebase.Auth;
using Firebase.Auth.Requests;

namespace IgdrasilEngineEditorUtilities.Tools.Firebase.CustomToken;

internal class SignInCustomToken : FirebaseRequestBase<CustomTokenRequest, CustomTokenResponse>
{
    public SignInCustomToken(FirebaseAuthConfig config) : base(config) {}
    public async Task<FirebaseCredential> ExecuteAndParseAsync(CustomTokenRequest request)
    {
        var assertionResponse = await ExecuteAsync(request).ConfigureAwait(false);
        var credential = new FirebaseCredential()
        {
            ExpiresIn = assertionResponse.ExpiresIn,
            RefreshToken = assertionResponse.RefreshToken,
            IdToken = assertionResponse.IdToken
        };
        return credential;
    }

    protected override string UrlFormat =>
        "https://identitytoolkit.googleapis.com/v1/accounts:signInWithCustomToken?key={0}";
}