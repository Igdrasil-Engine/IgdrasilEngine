using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Runtime.GPU;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture,NonParallelizable,Category("Vulkan")]
public class ForgePresentRegressionTests
{
    [TestCase(false),TestCase(true),Apartment(ApartmentState.STA)]
    public void EmptyFramesPresentAcrossAllFrameSlotsWithoutInvalidCommandBuffers(bool validation)
    {
        if(!NativeLibrary.TryLoad("Bifrost",out var library))Assert.Ignore("Native Bifrost is unavailable.");
        NativeLibrary.Free(library);
        var selected=ComputeDeviceDescriptor.Enumerate().FirstOrDefault(d=>d.IsGpu && d.AdvertisesExternalInterop);
        var errors=new ConcurrentQueue<string>();
        ForgeLogging.SetCallback(m=>{if(m.Level>=ForgeLogLevel.Error)errors.Enqueue(m.Message);});
        try
        {
            using var graphics=selected!=null ? ForgeContext.CreateVulkan(selected.Name,validation:validation):ForgeContext.CreateVulkan(validation:validation);
            using var window=graphics.OpenWindow(new(){Width=128,Height=128,Title="Present command-buffer regression",FramesInFlight=2});
            var count=0;
            for(var i=0;i<32 && count<12;i++)
            {
                Assert.That(window.Update(),Is.True);
                using var frame=window.BeginFrame();if(frame==null)continue;
                frame.SetView(new());frame.Present();count++;
            }
            Assert.That(count,Is.EqualTo(12),"Exercise submission and reuse of every frame slot, even without meshes or shaders.");
        }
        finally{ForgeLogging.SetCallback(null);}
        Assert.That(errors,Is.Empty,string.Join(Environment.NewLine,errors));
    }
}