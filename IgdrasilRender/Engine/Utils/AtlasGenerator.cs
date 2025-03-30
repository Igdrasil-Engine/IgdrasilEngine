using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Utils.Logging;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Utils;

public static class AtlasGenerator
{
    public static ILogger? Logger = Igdrasil.Logger;
    public static RawImage GenerateAtlas(IReadOnlyList<RawImage> images, out IReadOnlyList<Remapper> remappers, int margin = 0)
    {
        if (images.Count == 0)
        {
            Logger?.Warning("Atlas generation failed. No images found.");
            throw new ArgumentException("No images provided.");
        }
        Logger?.Info("Generating atlas...");

        var size = new Vector2I(0, 0);
        var positions = new Vector2I[images.Count];
        var queue = new PriorityQueue<(RawImage, int), int>(images.Select((img, i) => ((img, i), -(int)((img.Width + 2 * margin) * (img.Height + 2 * margin)))));
        var spaces = new List<Box2>();
        while (queue.Count > 0)
        {
            var (image, index) = queue.Dequeue();
            var w = image.Width + 2 * margin;
            var h = image.Height + 2 * margin;
            
            var score = float.MaxValue;
            var selected = -1;
            for (var i = 0; i < spaces.Count; i++)
            {
                var space = spaces[i];
                if (space.Size.X < w) continue;
                if (space.Size.Y < h) continue;
                var result = space.Size.X * space.Size.Y - (w) * (h);
                if (result > score) continue;
                score = result;
                selected = i;
            }
            if (selected < 0)
            {
                var maxX = int.Max((int) w, size.X);
                var maxY = int.Max((int) h, size.Y);
                
                var score2 = maxY * (w + size.X) - size.Y * size.X - (w) * (h);
                var score1 = maxX * (h + size.Y) - size.Y * size.X - (w) * (h);

                if (score1 <= score2)
                {
                    positions[index] = new Vector2I(size.X, 0);

                    if (maxY == size.Y)
                    {
                        var box = new Box2(size.X, h, size.X + w, size.Y);
                        if (box.Size.X != 0 && box.Size.Y != 0) 
                            spaces.Add(box);
                    }
                    else
                    {
                        var box = new Box2(0, size.Y, size.X, h);
                        if (box.Size.X != 0 && box.Size.Y != 0) 
                            spaces.Add(box);
                    }
                    size = new Vector2I(size.X + (int) w, maxY);
                }
                else
                {
                    positions[index] = new Vector2I(0, size.Y);
                    if (maxX == size.X)
                    {
                        var box = new Box2(w, size.Y, size.X, size.Y + h);
                        if (box.Size.X != 0 && box.Size.Y != 0) 
                            spaces.Add(box);
                    }
                    else
                    {
                        var box = new Box2(size.X, 0, w, size.Y);
                        if (box.Size.X != 0 && box.Size.Y != 0) 
                            spaces.Add(box);
                    }
                    size = new Vector2I(maxX, size.Y + (int) h);
                }
            }
            else
            {
                var space = spaces[selected];
                spaces.RemoveAt(selected);
                positions[index] = new Vector2I((int) space.Min.X, (int) space.Min.Y);
                
                var center = space.Min + new Vector2(w, h);
                var a1 = new Box2(center.X, space.Min.Y, space.Max.X, center.Y);
                var a2 = new Box2(space.Min.X, center.Y, space.Max.X, space.Max.Y);
                var scoreA = (a1.Size.X + a1.Size.Y) * a1.Size.X * a1.Size.Y
                             + (a2.Size.X + a2.Size.Y) * a2.Size.X * a2.Size.Y;
                var b1 = new Box2(center.X, space.Min.Y, space.Max.X, space.Max.Y);
                var b2 = new Box2(space.Min.X, center.Y, center.X, space.Max.Y);
                var scoreB = (b1.Size.X + b1.Size.Y) * b1.Size.X * b1.Size.Y
                             + (b2.Size.X + b2.Size.Y) * b2.Size.X * b2.Size.Y;

                if (scoreA > scoreB)
                {
                    if (a1.Size.X * a1.Size.Y > 0) spaces.Add(a1);
                    if (a2.Size.X * a2.Size.Y > 0) spaces.Add(a2);
                }
                else
                {
                    if (b1.Size.X * b1.Size.Y > 0) spaces.Add(b1);
                    if (b2.Size.X * b2.Size.Y > 0) spaces.Add(b2);
                }
            }
        }
        
        var data = new byte[size.X * size.Y * 4];
        var buffer = new Remapper[images.Count];
        for (var i = 0; i < images.Count; i++)
        {
            var pos = positions[i];
            var image = images[i];
            var bits = image.ColorBits;
            var px = pos.X + margin;
            var py = pos.Y + margin;
            buffer[i] = new Remapper(new Box2(
                (float) px / size.X,
                (float) py / size.Y,
                (float) (px + image.Width) / size.X,
                (float) (py + image.Height) / size.Y
            ));
            
            for (var y = 0; y < image.Height; y++)
            {
                var globalLayer = (py + y) * size.X;
                var localLayer = y * image.Width;
                for (var x = 0; x < image.Width; x++)
                {
                    var globalIndex = (px + x + globalLayer) * 4;
                    var localIndex = (x + localLayer) * bits;
                    switch (bits)
                    {
                        case 1:
                            for (var j = 0; j < 4; j++)
                                data[globalIndex + j] = image.Data[localIndex];
                            break;
                        default:
                            for (var j = 0; j < bits; j++)
                                data[globalIndex + j] = image.Data[localIndex + j];
                            for (var j = bits; j < 4; j++)
                                data[globalIndex + j] = 255;
                            break;
                    }
                }
            }
        }
        remappers = buffer;
        Logger?.Info("Atlas generation completed!");
        return new RawImage((uint)size.X, (uint)size.Y, data);
    }

    public class Remapper
    {
        private readonly Box2 _globalSpace;

        protected internal Remapper(Box2 globalSpace)
        {
            _globalSpace = globalSpace;
        }

        public Vector2 Remap(Vector2 uv) =>
            new(
                MathUtils.Lerp(_globalSpace.Min.X, _globalSpace.Max.X, uv.X),
                MathUtils.Lerp(_globalSpace.Min.Y, _globalSpace.Max.Y, uv.Y)
            );
        
        public Box2 UV => _globalSpace;
    }
}