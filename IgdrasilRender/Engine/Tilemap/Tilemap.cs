using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shaders;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.References;
using IgdrasilEngine.Engine.IO.Serializables;
using IgdrasilEngine.Engine.Mathematics.Boxes;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Transformables;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Structures;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Tilemap;

/// <summary>
/// Тайлмап.
/// </summary>
/// <typeparam name="T">Тип тайла.</typeparam>
public class Tilemap<T> : RenderData, IAssetSerializable where T : Tile
{
    /// <summary>
    /// Сущность, к которой привязан тайлмап.
    /// </summary>
    [SerializableField] public override Entity? Entity { get; protected set; }

    /// <summary>
    /// Размер сетки тайлмапа.
    /// </summary>
    private FVector2 _gridSize = FVector2.One;
    /// <summary>
    /// Размер сетки тайлмапа.
    /// </summary>
    [SerializableField]
    [ShowInInspector]
    public FVector2 GridSize
    {
        get => _gridSize;
        set {
            _gridSize = value;
            OnGridResize?.Invoke();
        }
    }
    /// <summary>
    /// Размер чанка тайлмапа.
    /// </summary>
    private IVector3 _chunkSize = new(64, 64, 64);
    [SerializableField]
    [ShowInInspector]
    public IVector3 ChunkSize
    {
        get => _chunkSize;
        set {
            _chunkSize = value;
            _tilemap.GridSize = ChunkSize;
            _data.GridSize = ChunkSize;
            OnChunkResize?.Invoke();
        }
    }

    /// <summary>
    /// Материалы тайлмапа.
    /// </summary>
    [SerializableField, ShowInInspector] public Material?[] TileMaterials { get; set; }
    /// <summary>
    /// Материалы тайлмапа.
    /// </summary>
    protected internal override Material?[] Materials => TileMaterials;

    /// <summary>
    /// Словарь имен тайлов в тайлмапе.
    /// </summary>
    [SerializableField] private readonly Dictionary<string, int> _tileNames = [];
    /// <summary>
    /// Словарь масок тайлов в тайлмапе.
    /// </summary>
    [SerializableField] private readonly Dictionary<int, string> _tileMasks = [];
    /// <summary>
    /// Словарь тайлов в тайлмапе.
    /// </summary>
    [SerializableField] private readonly Dictionary<int, T> _tiles = [];
    /// <summary>
    /// Тайлмап.
    /// </summary>
    [SerializableField] private readonly ChunkedDictionary3DI<int> _tilemap = [];
    /// <summary>
    /// Данные тайлов.
    /// </summary>
    private readonly ChunkedDictionary3DI<Dictionary<string, object>> _data = [];
    /// <summary>
    /// Отрисовщик тайлмапа.
    /// </summary>
    private readonly TilemapDrawable<T> _drawable;
    /// <summary>
    /// Минимальная точка занимаемой области тайлмапа.
    /// </summary>
    [SerializableField] private FVector3 _boxMin;
    /// <summary>
    /// Максимальная точка занимаемой области тайлмапа.
    /// </summary>
    [SerializableField] private FVector3 _boxMax;
    
    /// <summary>
    /// Режим смешивания тайлмапа.
    /// </summary>
    [SerializableField] public BlendingFactor SourceBlend = BlendingFactor.SrcAlpha;
    /// <summary>
    /// Режим смешивания тайлмапа.
    /// </summary>
    [SerializableField] public BlendingFactor DestinationBlend = BlendingFactor.OneMinusSrcAlpha;
    /// <summary>
    /// Событие изменения тайла в тайлмапе.
    /// </summary>
    public event Action<Tilemap<T>, IVector3, bool>? OnTileChanged;
    /// <summary>
    /// Событие изменения размера сетки тайлмапа.
    /// </summary>
    public event Action? OnGridResize;
    /// <summary>
    /// Событие изменения размера чанка тайлмапа.
    /// </summary>
    public event Action? OnChunkResize;

    /// <summary>
    /// Создает новый тайлмап.
    /// </summary>
    public Tilemap()
    {
        _boxMin = FVector3.Zero;
        _boxMax = FVector3.Zero;
        _drawable = new TilemapDrawable<T>(this);
    }

    /// <summary>
    /// Добавляет тайл в тайлмап.
    /// </summary>
    /// <param name="name">Имя тайла.</param>
    /// <param name="tile">Тайл для добавления.</param>
    public void AddTileToTilemap(string name, T tile)
    {
        var uid = UID.GenerateInt(_tiles.Keys.Append(0));
        _tiles[uid] = tile;
        _tileNames[name] = uid;
    }
    /// <summary>
    /// Удаляет тайл из тайлмапа.
    /// </summary>
    /// <param name="name">Имя тайла.</param>
    public void RemoveTileFromTilemap(string name)
    {
        if (!_tileNames.TryGetValue(name, out var tileName)) return;
        _tiles.Remove(tileName);
        _tileNames.Remove(name);
    }

    /// <summary>
    /// Проверяет наличие тайла в тайлмапе.
    /// </summary>
    /// <param name="tileName">Имя тайла.</param>
    /// <returns>Возвращает true, если тайл с указанным именем существует в тайлмапе, иначе false.</returns>
    public bool HasTileInTilemap(string tileName) => _tileNames.ContainsKey(tileName);
    /// <summary>
    /// Возвращает идентификатор тайла по его имени.
    /// </summary>
    /// <param name="tileName">Имя тайла.</param>
    /// <returns>Идентификатор тайла.</returns>
    public int GetTileID(string tileName) => _tileNames.GetValueOrDefault(tileName);
    /// <summary>
    /// Возвращает имя тайла по его идентификатору.
    /// </summary>
    /// <param name="tileId">Идентификатор тайла.</param>
    /// <returns>Имя тайла.</returns>
    public string? GetTileName(int tileId) => 
        _tileMasks.TryGetValue(tileId, out var tileName) ? tileName : null;
    /// <summary>
    /// Возвращает имя тайла по его позиции в тайлмапе.
    /// </summary>
    /// <param name="pos">Позиция тайла в тайлмапе.</param>
    /// <returns>Имя тайла.</returns>
    public string? GetTileName(IVector3 pos) => 
        _tileMasks.TryGetValue(GetTileID(pos), out var tileName) ? tileName : null;

    /// <summary>
    /// Возвращает тайл по его имени.
    /// </summary>
    /// <param name="tileName">Имя тайла.</param>
    /// <returns>Тайл.</returns>
    public T? GetTile(string tileName) => _tiles.GetValueOrDefault(GetTileID(tileName));
    /// <summary>
    /// Возвращает тайл по его идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор тайла.</param>
    /// <returns>Тайл.</returns>
    public T? GetTile(int id) => _tiles.GetValueOrDefault(id);

    /// <summary>
    /// Устанавливает тайл на сетку тайлмапа.
    /// </summary>
    /// <param name="position">Позиция тайла на сетке тайлмапа.</param>
    /// <param name="tileName">Имя тайла.</param>
    public void SetTile(IVector3 position, string tileName)
    {
        if (!_tileNames.TryGetValue(tileName, out var value)) return;
        SetTile(position, value);
    }

    /// <summary>
    /// Устанавливает тайл на сетку тайлмапа.
    /// </summary>
    /// <param name="position">Позиция тайла на сетке тайлмапа.</param>
    /// <param name="id">Идентификатор тайла.</param>
    public void SetTile(IVector3 position, int id)
    {
        if (_tilemap.ContainsKey(position))
            RemoveTile(position);

        _tilemap.Add(position, id);
        _data.Add(position, new Dictionary<string, object>());
        OnTileChanged?.Invoke(this, position, true);

        var pos = new FVector2(
            GridSize.X * (position.X - 0.5f),
            GridSize.Y * (position.Y - 0.5f)
        );

        _boxMin.X = MathF.Min(_boxMin.X, pos.X);
        _boxMin.Y = MathF.Min(_boxMin.Y, pos.Y);
        _boxMax.X = MathF.Max(_boxMax.X, pos.X + GridSize.X);
        _boxMax.Y = MathF.Max(_boxMax.Y, pos.Y + GridSize.Y);
    }

    /// <summary>
    /// Удаляет тайл из сетки тайлмапа.
    /// </summary>
    /// <param name="position">Позиция тайла на сетке тайлмапа.</param>
    public void RemoveTile(IVector3 position)
    {
        OnTileChanged?.Invoke(this, position, false);
        _tilemap.Remove(position);
        _data.Remove(position);
    }

    /// <summary>
    /// Проверяет, существует ли тайл на указанной позиции в сетке тайлмапа.
    /// </summary>
    /// <param name="position">Позиция тайла на сетке тайлмапа.</param>
    /// <returns>Возвращает true, если тайл существует, иначе false.</returns>
    public bool HasTile(IVector3 position) => _tilemap.ContainsKey(position);
    /// <summary>
    /// Возвращает идентификатор тайла на указанной позиции в сетке тайлмапа.
    /// </summary>
    /// <param name="position">Позиция тайла на сетке тайлмапа.</param>
    /// <returns>Идентификатор тайла.</returns>
    public int GetTileID(IVector3 position) => _tilemap.GetValueOrDefault(position);

    /// <summary>
    /// Возвращает тайл на указанной позиции в сетке тайлмапа.
    /// </summary>
    /// <param name="position">Позиция тайла на сетке тайлмапа.</param>
    /// <returns>Тайл.</returns>
    public T? GetTile(IVector3 position) => _tiles.GetValueOrDefault(GetTileID(position));

    /// <summary>
    /// Берет пользовательские данные тайла на указанной позиции в сетке тайлмапа.
    /// </summary>
    /// <param name="position">Позиция тайла на сетке тайлмапа.</param>
    /// <returns>Пользовательские данные тайла.</returns>
    public Dictionary<string, object>? GetTileData(IVector3 position) => _data.TryGetValue(position, out var data) ? data : null;

    /// <summary>
    /// Возвращает все занятые позиции в тайлмапе.
    /// </summary>
    /// <returns>Все занятые позиции в тайлмапе.</returns>
    public IEnumerable<IVector3> GetTakenPositions() => _tilemap.Keys;

    /// <summary>
    /// Возвращает все занятые позиции в тайлмапе, попадающие в указанный объем просмотра.
    /// </summary>
    /// <param name="view">Объем просмотра.</param>
    /// <returns>Все занятые позиции в тайлмапе, попадающие в указанный объем просмотра.</returns>
    public IEnumerable<IVector3> GetTakenPositions(FBox3 view) => _tilemap.Keys;

    /// <summary>
    /// Преобразует мировую позицию в позицию тайлмапа.
    /// </summary>
    /// <param name="worldPosition">Мировая позиция.</param>
    /// <returns>Позиция тайлмапа.</returns>
    public IVector3? WorldToTilemap(FVector3 worldPosition)
    {
        var mtx = Entity?.GetComponent<FTransform3D>()?.ToMatrix().Inverse;
        if (!mtx.HasValue) return null;
        var pos = mtx.Value * new FVector4(worldPosition);
        return new IVector3(
            (int) float.Round(pos.X / GridSize.X),
            (int) float.Round(pos.Y / GridSize.Y),
            (int) float.Round(pos.Z)
        );
    }
    /// <summary>
    /// Преобразует позицию тайлмапа в мировую позицию.
    /// </summary>
    /// <param name="tilePosition">Позиция тайлмапа.</param>
    /// <returns>Мировая позиция.</returns>
    public FVector2? TilemapToWorld(IVector3 tilePosition)
    {
        var mtx = Entity?.GetComponent<FTransform3D>()?.ToMatrix();
        if (!mtx.HasValue) return null;
        var pos = mtx.Value * new FVector4(
            tilePosition.X * GridSize.X,
            tilePosition.Y * GridSize.Y,
            tilePosition.Z,
            1
        );
        return new FVector2(pos.X, pos.Y);
    }

    /// <summary>
    /// Возвращает отрисовщик тайлмапа.
    /// </summary>
    /// <returns>Отрисовщик тайлмапа.</returns>
    public override IDrawable GetDrawable() => _drawable;

    /// <summary>
    /// Возвращает занимаемый размер тайлмапа.
    /// </summary>
    /// <returns>Занимаемый размер тайлмапа.</returns>
    public override FBox3 GetDrawableSize() => new(_boxMin, _boxMax);

    /// <summary>
    /// Сериализует тайлмап.
    /// </summary>
    /// <param name="block">Блок данных для сериализации.</param>
    /// <param name="bundle">Пакет ассетов.</param>
    /// <param name="blocks">Словарь блоков данных.</param>
    void IAssetSerializable.Serialize(BundleDataBlock block, AssetBundle bundle, IDictionary<object, BundleDataBlock> blocks)
    {
        block.References.Add("Data", new ArrayReference(_data.Select(pair => bundle.GenerateReference(
            new KeyValuePair<IVector3, TileData>(pair.Key, new TileData(pair.Value)), blocks)).ToList()));
    }

    /// <summary>
    /// Десериализует тайлмап.
    /// </summary>
    /// <param name="block">Блок данных для десериализации.</param>
    /// <param name="bundle">Пакет ассетов.</param>
    /// <param name="objects">Словарь объектов.</param>
    void IAssetSerializable.Deserialize(BundleDataBlock block, AssetBundle bundle, IDictionary<Guid, object> objects)
    {
        var dictionary = block.References["Data"].Get(typeof(Dictionary<IVector3, TileData>), 
            guid => bundle.Deserialize(guid, objects)) as Dictionary<IVector3, TileData>;
        foreach (var (key, tileData) in dictionary)
            _data[key] = tileData.Data;
        foreach (var (key, value) in _tileNames)
            _tileMasks[value] = key;
    }

    /// <summary>
    /// Класс, представляющий данные тайла.
    /// </summary>
    private class TileData
    {
        /// <summary>
        /// Создает новые данные тайла.
        /// </summary>
        /// <param name="data">Данные тайла.</param>
        public TileData(Dictionary<string, object> data)
        {
            Data = data;
        }

        /// <summary>
        /// Данные тайла.
        /// </summary>
        [SerializableField] public Dictionary<string, object> Data { get; private set; }
    }
}