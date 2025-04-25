using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;
namespace IgdrasilEngine.Engine.Tilemap.Collision;

public class TilemapColliderController : ECS.System
{
    public override void OnStart(Entity entity)
    {
        var tilemap = entity.GetComponent<Tilemap<TileWithColliders>>();
        if (tilemap == null) return;
        tilemap.OnTileChanged += OnTileChanged;
        foreach (var position in tilemap.GetTakenPositions())
            OnTileChanged(tilemap, position, true);
        
    }

    public override void OnEnd(Entity entity)
    {
        var tilemap = entity.GetComponent<Tilemap<TileWithColliders>>();
        if (tilemap == null) return;
        tilemap.OnTileChanged -= OnTileChanged;
    }

    private static void OnTileChanged(Tilemap<TileWithColliders> tilemap, Vector3I position, bool placed)
    {
        var tile = tilemap.GetTile(position)!;
        var data = tilemap.GetTileData(position)!;
        if (placed)
        {
            var colliders = new Collider2D[tile.Colliders.Count];
            for (var i = 0; i < tile.Colliders.Count; i++)
            {
                colliders[i] = new Collider2D(
                    tile.Colliders[i],
                    new Vector2I(position.X, position.Y),
                    tilemap.Entity
                );
                Physics.Physics.AddCollider(colliders[i]);
            }

            data.Add("colliders", colliders);
        }
        else if (data.TryGetValue("colliders", out var obj) && obj is Collider2D[] colliders)
        {
            foreach (var collider in colliders)
                Physics.Physics.RemoveCollider(collider);
        }
        else throw new NullReferenceException("Could not find colliders data!");
    }

    private class Collider2D : AbstractBoxCollider2D
    {
        private Entity? _entity;
    
        public sealed override Entity? Entity
        {
            get => _entity;
            protected set
            {
                var transform = _entity?.GetComponent<Transform>();
                if (transform != null) transform.OnChange.Remove(OnChange);

                _entity = value;
            
                transform = _entity?.GetComponent<Transform>();
                if (transform is not null) transform.OnChange.Add(OnChange);
            }
        }
        private readonly Vector2I _gridPosition;
        private readonly Tilemap<TileWithColliders> _tilemap;

        public Collider2D(TileCollider collider, Vector2I gridPosition, Entity? entity)
        {
            _gridPosition = gridPosition;
            Entity = entity;
            _tilemap = entity?.GetComponent<Tilemap<TileWithColliders>>() 
                       ?? throw new ArgumentException("Entity has no tilemap!");
            _tilemap.OnGridResize += OnChange;
            Position = collider.Position;
            Scale = collider.Scale;
            Rotation = collider.Rotation;
            Center = collider.Center;
        }

        protected override Matrix3x3 BaseTransform
        {
            get
            {
                var transform = Entity?.GetComponent<Transform>()?.ToMatrix() ?? Matrix4x4.Identity;
                Matrix4x4.Translate(ref transform, new Vector3(_gridPosition.X, _gridPosition.Y, 0));
                Matrix4x4.Scale(ref transform, new  Vector3(_tilemap.GridSize));
                return Matrix3x3.Extract(transform);
            }
        }

        protected override Entity? Source => Entity;
        private void OnChange()
        {
            Location?.Relocate();
        }
    }
}