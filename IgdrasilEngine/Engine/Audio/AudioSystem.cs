using Silk.NET.OpenAL;

namespace IgdrasilEngine.Engine.Audio;

internal static class AudioSystem
{
    private static AL _al;
    private static ALContext _context;
    public static void Initialize()
    {
        _al = AL.GetApi();
        _context = ALContext.GetApi();
    }
    
    

    public static void Dispose()
    {
        _al.Dispose();
        _context.Dispose();
    }
}