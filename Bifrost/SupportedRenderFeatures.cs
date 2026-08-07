namespace IgdrasilEngine.Engine.Bifrost;

[Flags]
public enum SupportedRenderFeatures
{
    DirectRendering = 1 << 0,
    ModernRendering = 1 << 1,
    DynamicRendering = 1 << 2,
    
}