using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Text.RegularExpressions;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Input;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Tilemap;
using IgdrasilEngine.Engine.Transformables;
using IgdrasilProjectTests.Controllers.Components;
using Vector2 = IgdrasilEngine.Engine.Mathematics.Vectors.FVector2;
using Vector3 = IgdrasilEngine.Engine.Mathematics.Vectors.FVector3;

namespace IgdrasilProjectTests.Controllers;

public partial class CameraController<T> : IgdrasilEngine.Engine.ECS.System where T : Tile
{
    [SerializableField, ShowInInspector] public ulong TilemapSeed = 0;
    
    [SerializableField, ShowInInspector] public string[] MidTileNames;
    
    [SerializableField, ShowInInspector] public string[] LeftTileNames;
    
    [SerializableField, ShowInInspector] public string[] RightTileNames;
    
    [SerializableField, ShowInInspector] public string[] UpTileNames;
    
    [SerializableField, ShowInInspector] public string[] DownTileNames;
    
    [SerializableField, ShowInInspector] public string[] UpLeftTileNames;
    
    [SerializableField, ShowInInspector] public string[] UpRightTileNames;
    
    [SerializableField, ShowInInspector] public string[] DownLeftTileNames;
    
    [SerializableField, ShowInInspector] public string[] DownRightTileNames;
    
    [SerializableField, ShowInInspector] public string[] InverseUpLeftTileNames;
    
    [SerializableField, ShowInInspector] public string[] InverseUpRightTileNames;
    
    [SerializableField, ShowInInspector] public string[] InverseDownLeftTileNames;
    
    [SerializableField, ShowInInspector] public string[] InverseDownRightTileNames;
    
    public override void OnUpdate(Entity entity, float deltaTime)
    {
        var supplier = entity.GetComponent<CameraControllerSupplier<T>>();
        if (supplier == null) return;

        if (InputSystem.ActiveInputSystem == null) return;

        if (InputSystem.ActiveInputSystem.TryGet<Vector2>("Movement", out var movement) && movement.IsPerforming)
        { 
            var zoom = supplier.Zoom;
            if (zoom <= 0.0f) zoom = 1 / (1 - zoom);
            Move(entity, movement.Value * (supplier.MovementSpeed * deltaTime * zoom));
        }

        if (InputSystem.ActiveInputSystem.TryGet<float>("Zoom", out var zoomAction) && zoomAction.IsPerforming)
            Zoom(supplier, zoomAction.Value);
        
        if (InputSystem.ActiveInputSystem.TryGet<Vector2>("LMB", out var leftButtonAction) && leftButtonAction.IsPerforming) 
            LeftButtonAction(entity, supplier, leftButtonAction.Value);
        if (InputSystem.ActiveInputSystem.TryGet<Vector2>("RMB", out var rightButtonAction) && rightButtonAction.IsPerforming) 
            RightButtonAction(entity, supplier, rightButtonAction.Value);
    }

    private static void Move(Entity entity, Vector2 delta)
    {
        var component = entity.GetComponent<FTransform3D>();
        if (component == null) return;
        component.Position += new Vector3(delta, 0);
    }

    private void Zoom(CameraControllerSupplier<T> supplier, float delta)
    {
        supplier.Zoom += supplier.ZoomSpeed * delta;
        
        var zoom = supplier.Zoom;
        if (zoom <= 0.0f) zoom = 1 / (1 - zoom);
        
        // supplier.Cursor.State. = new Vector3(zoom, zoom, 1);
    }



    private readonly IVector3[] AdjacentTiles = {
        new(-1, -1, 0),
        new(0, -1, 0),
        new(1, -1, 0),
        new(1, 0, 0),
        new(1, 1, 0),
        new(0, 1, 0),
        new(-1, 1, 0),
        new(-1, 0, 0)
    };

    private const int Depth = 2;

    private void LeftButtonAction(Entity entity, CameraControllerSupplier<T> supplier, Vector2 mousePosition)
    {
        var viewport = entity.GetComponent<Camera>()?.Viewport;
        if (viewport == null) return;
        
        var point = viewport.ScreenToWorld(mousePosition);
        var pos = supplier.Tilemap.WorldToTilemap(new Vector3(point.X, -point.Y, 0));
        if (!pos.HasValue) return;
        supplier.Tilemap.SetTile(pos.Value, "unresolved_simple");
        UpdateTile(supplier.Tilemap, pos.Value, Depth);
    }
    private void RightButtonAction(Entity entity, CameraControllerSupplier<T> supplier, Vector2 mousePosition)
    {
        var viewport = entity.GetComponent<Camera>()?.Viewport;
        if (viewport == null) return;
        
        var point = viewport.ScreenToWorld(mousePosition);
        var pos = supplier.Tilemap.WorldToTilemap(new Vector3(point.X, point.Y, 0));
        if (pos.HasValue)
        {
            supplier.Tilemap.RemoveTile(pos.Value);
            foreach (var shift in AdjacentTiles)
                UpdateTile(supplier.Tilemap, pos.Value + shift, Depth);
        }
    }

    private void UpdateTile(Tilemap<T> tilemap, IVector3 position, int depth)
    {
        var tiles = new string?[3, 3];
        for (var y = 0; y < 3; y++)
        for (var x = 0; x < 3; x++)
            tiles[x, y] = tilemap.GetTileName(position + new IVector3(x - 1, y - 1, 0));
        
        if (RegexMatch(tiles[1,1],"unresolved_simple"))
            SetTile(tilemap, position, depth, MidTileNames);
        if (!RegexMatch(tiles[1, 1], ".+_simple.*")) return;
        var flag = 0;
        for (var i = 0; i < 8; i++)
        {
            var pos = AdjacentTiles[i];
            if (RegexMatch(tiles[pos.X + 1, pos.Y + 1], ".+_simple.*"))
                flag |= 1 << i;
        }
        switch (flag)
        {
            case 0b11111111:
                SetTile(tilemap, position, depth, MidTileNames);
                break;
            case 0b00111110 or 0b01111110 or 0b00111111 or 0b01111111:
                SetTile(tilemap, position, depth, LeftTileNames);
                break;
            case 0b11100011 or 0b11110011 or 0b11100111 or 0b11110111:
                SetTile(tilemap, position, depth, RightTileNames);
                break;
            case 0b11111000 or 0b11111100 or 0b11111001 or 0b11111101:
                SetTile(tilemap, position, depth, UpTileNames);
                break;
            case 0b10001111 or 0b11001111 or 0b10011111 or 0b11011111:
                SetTile(tilemap, position, depth, DownTileNames);
                break;
            case 0b00001110 or 0b00011110 or 0b00001111:
                SetTile(tilemap, position, depth, DownLeftTileNames);
                break;
            case 0b10000011 or 0b11000011 or 0b10000111:
                SetTile(tilemap, position, depth, DownRightTileNames);
                break;
            case 0b00111000 or 0b01111000 or 0b00111100:
                SetTile(tilemap, position, depth, UpLeftTileNames);
                break;
            case 0b11100000 or 0b11100001 or 0b11110000:
                SetTile(tilemap, position, depth, UpRightTileNames);
                break;
            case 0b11111011:
                SetTile(tilemap, position, depth, InverseUpLeftTileNames);
                break;
            case 0b11111110:
                SetTile(tilemap, position, depth, InverseUpRightTileNames);
                break;
            case 0b10111111:
                SetTile(tilemap, position, depth, InverseDownLeftTileNames);
                break;
            case 0b11101111:
                SetTile(tilemap, position, depth, InverseDownRightTileNames);
                break;
        }
    }

    private static bool RegexMatch(string? value, [StringSyntax(StringSyntaxAttribute.Regex)] string? pattern) => 
        value == pattern || (value != null && pattern != null && Regex.IsMatch(value, pattern));
    
    private void SetTile(Tilemap<T> tilemap, IVector3 position, int depth, string[] variants)
    {
        var state0 = TilemapSeed;
        var state1 = (ulong) position.X;
        state1 ^= BitOperations.RotateLeft((ulong) position.Y, 19);
        state1 ^= BitOperations.RotateLeft((ulong) position.Z, 41);

        for (var y = 0; y < 3; y++)
        {
            var s0 = state0;
            var s1 = state1 ^ s0;

            state0 = (s0 << 55 | s0 >> 9) ^ s1 ^ s1 << 14;
            state1 = s1 << 36 | s1 >> 28;
        }

        var variant = variants[(int)((state0 + state1) % (ulong)variants.Length)];
        if (tilemap.GetTileName(position) == variant) return;
        tilemap.SetTile(position, variant);
        
        foreach (var pos in AdjacentTiles)
            UpdateTile(tilemap, position + pos, depth--);
    }
} 