using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Editor.Tools;

public static class AtlasGenerator
{
    public static RawImage GenerateAtlas(IReadOnlyList<RawImage> images, out IReadOnlyList<Remapper> remappers)
    {
        if (images.Count == 0) 
            throw new ArgumentException("No images provided.");

        var size = new Vector2I(0, 0);
        var positions = new Vector2I[images.Count];
        var queue = new PriorityQueue<(RawImage, int), int>(images.Select((img, i) => ((img, i), -(int)(img.Width * img.Height))));
        var spaces = new List<Box2>();
        while (queue.Count > 0)
        {
            var (image, index) = queue.Dequeue();
            
            var score = float.MaxValue;
            var selected = -1;
            for (var i = 0; i < spaces.Count; i++)
            {
                var space = spaces[i];
                if (space.Size.X < image.Width) continue;
                if (space.Size.Y < image.Height) continue;
                var result = space.Size.X * space.Size.Y - image.Width * image.Height;
                if (result > score) continue;
                score = result;
                selected = i;
            }
            if (selected < 0)
            {
                var maxX = int.Max((int) image.Width, size.X);
                var maxY = int.Max((int) image.Height, size.Y);
                
                var score2 = maxY * (image.Width + size.X) - size.Y * size.X - image.Width * image.Height;
                var score1 = maxX * (image.Height + size.Y) - size.Y * size.X - image.Width * image.Height;

                if (score1 <= score2)
                {
                    positions[index] = new Vector2I(size.X, 0);

                    if (maxY == size.Y)
                    {
                        var box = new Box2(size.X, image.Height, size.X + image.Width, size.Y);
                        if (box.Size.X != 0 && box.Size.Y != 0) 
                            spaces.Add(box);
                    }
                    else
                    {
                        var box = new Box2(0, size.Y, size.X, image.Height);
                        if (box.Size.X != 0 && box.Size.Y != 0) 
                            spaces.Add(box);
                    }
                    size = new Vector2I(size.X + (int) image.Width, maxY);
                }
                else
                {
                    positions[index] = new Vector2I(0, size.Y);
                    if (maxX == size.X)
                    {
                        var box = new Box2(image.Width, size.Y, size.X, size.Y + image.Height);
                        if (box.Size.X != 0 && box.Size.Y != 0) 
                            spaces.Add(box);
                    }
                    else
                    {
                        var box = new Box2(size.X, 0, image.Width, size.Y);
                        if (box.Size.X != 0 && box.Size.Y != 0) 
                            spaces.Add(box);
                    }
                    size = new Vector2I(maxX, size.Y + (int) image.Height);
                }
            }
            else
            {
                var space = spaces[selected];
                spaces.RemoveAt(selected);
                positions[index] = new Vector2I((int) space.Min.X, (int) space.Min.Y);
                
                var center = space.Min + new Vector2(image.Width, image.Height);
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
            buffer[i] = new Remapper(new Box2(
                (float) pos.X / size.X,
                (float) pos.Y / size.Y,
                (float) (pos.X + image.Width) / size.X,
                (float) (pos.Y + image.Height) / size.Y
            ));
            
            for (var y = 0; y < image.Height; y++)
            {
                var globalLayer = (pos.Y + y) * size.X;
                var localLayer = y * image.Width;
                for (var x = 0; x < image.Width; x++)
                {
                    var globalIndex = (pos.X + x + globalLayer) * 4;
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