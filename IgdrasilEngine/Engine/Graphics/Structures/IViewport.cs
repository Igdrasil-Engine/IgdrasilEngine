using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Graphics.Structures;

public interface IViewport
{
    public Vector3 WorldToView(Vector3 vec);

    public Matrix4x4 WorldToView(Matrix4x4 mtx);
    public Vector3 ViewToWorld(Vector3 vec);

    public Matrix4x4 ViewToWorld(Matrix4x4 mtx);
    public Vector2I ViewToScreen(Vector3 vec);
    public Vector3 ScreenToView(Vector2I vec);
    public Vector2I WorldToScreen(Vector3 vec);
    public Vector3 ScreenToWorld(Vector2I vec);
}