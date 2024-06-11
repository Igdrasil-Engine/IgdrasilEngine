
namespace IgdrasilEngine.Engine.IO.Implementations.Plane;

// public class TextureLink : IFileFormat<Dictionary<string, Texture>>
// {
//     public string ImageSavePath = "textures";
//     
//     public void Save(string file, Dictionary<string, Texture> data)
//     {
//         Directory.CreateDirectory(ImageSavePath);
//         var lines = new string[data.Count];
//         var index = 0;
//         foreach (var key in data.Keys)
//         {
//             var savePath = ImageSavePath + "/" + key + ".png";
//             data[key].CopyToImage().SaveToFile(savePath);
//             lines[index] = key + " | " + savePath;
//             index++;
//         }
//         File.WriteAllLines(file, lines);
//     }
//
//     public Dictionary<string, Texture> Load(string file)
//     {
//         var data = new Dictionary<string, Texture>();
//         var lines = File.ReadAllLines(file);
//         foreach (var line in lines)
//         {
//             var strings = line.Split(" | ");
//             data.Add(strings[0], new Texture(strings[1]));
//         }
//         return data;
//     }
// }