namespace IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;

public class VersionedData<T>(
    T value,
    Version version
)
{
    public T Value => value;
    public Version Version => version;
}