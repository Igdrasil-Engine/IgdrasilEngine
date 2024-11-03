namespace IgdrasilEngineEditorUtilities.Tools.Firebase.CustomToken;

internal class CustomTokenResponse
{
    public string IdToken { get; set; }

    public string RefreshToken { get; set; }

    public int ExpiresIn { get; set; }
}