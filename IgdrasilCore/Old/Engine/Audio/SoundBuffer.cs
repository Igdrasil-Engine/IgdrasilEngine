using IgdrasilEngine.Engine.IO;

namespace IgdrasilEngine.Engine.Audio;

public class SoundBuffer
{
    // TODO: Rewrite sound handling protocol
    // private static Dictionary<string, SFML.Audio.SoundBuffer> _soundBuffers = new();
    //
    // public static void Load(string file, IFileFormat<Dictionary<string, SFML.Audio.SoundBuffer>> format)
    // {
    //     _soundBuffers = format.Load(file);
    // }
    // public static void Save(string file, IFileFormat<Dictionary<string, SFML.Audio.SoundBuffer>> format) 
    // {
    //     format.Save(file, _soundBuffers);
    // }
    //
    // public static void Add(string name, string filepath)
    // {
    //     _soundBuffers.Add(name, new SFML.Audio.SoundBuffer(filepath));
    // }
    // public static bool Has(string name)
    // {
    //     return _soundBuffers.ContainsKey(name);
    // }
    // public static SFML.Audio.SoundBuffer GetBuffer(string name)
    // {
    //     return _soundBuffers[name];
    // }
    // public static Sound Get(string name)
    // {
    //     return new Sound(_soundBuffers[name]);
    // }
}