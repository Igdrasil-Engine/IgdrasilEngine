using System.Drawing;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shading;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.Objects.Components;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Render.Components;

public abstract class DrawableData : Component, IComparable<DrawableData>
{
    [SerializableField] [EditInInspector] public float ZIndex;
    [SerializableField] [EditInInspector] public Material? Material = null;
    [SerializableField] [EditInInspector] public BlendingFactor BaseBlend = BlendingFactor.SrcAlpha;
    [SerializableField] [EditInInspector] public BlendingFactor DrawableBlend = BlendingFactor.OneMinusSrcAlpha;

    public abstract IDrawable? GetDrawable();
    public abstract Box2 GetDrawableSize();


    public int CompareTo(DrawableData? other)
    {
        return other == null ? 0 : ZIndex.CompareTo(other.ZIndex);
    }
}