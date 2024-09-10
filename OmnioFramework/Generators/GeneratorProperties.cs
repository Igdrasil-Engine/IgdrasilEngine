namespace OmnioFramework.Generators;

public struct GeneratorProperties
{
    public ulong Seed;
    public uint MapSize;

    public GeneratorProperties(ulong seed, uint mapSize)
    {
        Seed = seed;
        MapSize = mapSize;
    }
}