using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;
namespace IgdrasilEngine.Engine.Tilemap.Collision;

public class TilemapColliderController : ECS.System
{
    public override void OnStart(Entity entity)
    {
        var tilemap = entity.GetFirstComponent<Tilemap<TileWithColliders>>();
        if (tilemap == null) return;
        tilemap.OnTileChanged += OnTileChanged;
        foreach (var position in tilemap.GetTakenPositions())
            OnTileChanged(tilemap, position, true);
        
    }

    public override void OnEnd(Entity entity)
    {
        var tilemap = entity.GetFirstComponent<Tilemap<TileWithColliders>>();
        if (tilemap == null) return;
        tilemap.OnTileChanged -= OnTileChanged;
    }

    private static void OnTileChanged(Tilemap<TileWithColliders> tilemap, Vector2I position, bool placed)
    {
        var tile = tilemap.GetTile(position)!;
        var data = tilemap.GetTileData(position)!;
        if (placed)
        {
            var colliders = new Collider[tile.Colliders.Count];
            for (var i = 0; i < tile.Colliders.Count; i++)
            {
                colliders[i] = new Collider(
                    tile.Colliders[i],
                    position,
                    tilemap.Entity
                );
                Physics.Physics.AddCollider(colliders[i]);
            }

            data.Add("colliders", colliders);
        }
        else if (data.TryGetValue("colliders", out var obj) && obj is Collider[] colliders)
        {
            foreach (var collider in colliders)
                Physics.Physics.RemoveCollider(collider);
        }
        else throw new NullReferenceException("Could not find colliders data!");
    }
    
    private class Collider : AbstractBoxCollider
    {
        private Entity? _entity;
    
        public sealed override Entity? Entity
        {
            get => _entity;
            internal set
            {
                var transform = _entity?.GetFirstComponent<Transform>();
                if (transform != null) transform.OnChange.Remove(OnChange);

                _entity = value;
            
                transform = _entity?.GetFirstComponent<Transform>();
                if (transform is not null) transform.OnChange.Add(OnChange);
            }
        }
        private readonly Vector2I _gridPosition;
        private readonly Tilemap<TileWithColliders> _tilemap;

        public Collider(TileCollider collider, Vector2I gridPosition, Entity? entity)
        {
            _gridPosition = gridPosition;
            Entity = entity;
            _tilemap = entity?.GetFirstComponent<Tilemap<TileWithColliders>>() 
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
                var transform = Entity?.GetFirstComponent<Transform>()?.ToMatrix() ?? Matrix3x3.Identity;
                Matrix3x3.Translate(ref transform, new Vector2(_gridPosition.X, _gridPosition.Y));
                Matrix3x3.Scale(ref transform, _tilemap.GridSize);
                return transform;
            }
        }

        protected override Entity? Source => Entity;
        private void OnChange()
        {
            Location?.Relocate();
        }
    }
}