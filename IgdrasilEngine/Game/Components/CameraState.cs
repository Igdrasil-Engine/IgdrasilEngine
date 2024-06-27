using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Game.Components;

public class CameraState
{
    [EditInInspector] public IRenderContext? Context;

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