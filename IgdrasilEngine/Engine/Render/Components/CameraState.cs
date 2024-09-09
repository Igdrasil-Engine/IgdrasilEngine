using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;

namespace IgdrasilEngine.Engine.Render.Components;

public class CameraState : Component
{
    [EditInInspector] public Viewport? Viewport;

    private ICameraProjection? _projection;
        
    [EditInInspector] public ICameraProjection? Projection
    {
        get => _projection;
        set
        {
            _projection = value;
            UpdateTransforms();
        }
    }

    private Box3 _cameraView;
    [EditInInspector] public Box3 CameraView
    {
        get => _cameraView;
        set
        {
            _cameraView = value;
            UpdateTransforms();
        }
    }

    public Matrix4x4 ViewTransform { get; private set; }
    public Matrix4x4 ViewTransformInverse { get; private set; }

    private void UpdateTransforms()
    {
        if (Projection == null) return;
        ViewTransform = Projection.ComputeTransform(CameraView);
        ViewTransformInverse = Projection.ComputeTransformInverse(CameraView);
    }
}