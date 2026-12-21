using Xunit;

namespace Roadmaps.Core.Tests;

public class LoaderTests
{
    [Fact]
    public void LoadJson_SiNoExisteElArchivo_LanzaFileNotFoundException()
    {
        
        var ruta = Path.Combine(AppContext.BaseDirectory, "TestData", "test1.json");
        
        var loader = new Loader();

        var roadmap = loader.LoadJson<Roadmap>(ruta);

        Assert.NotNull(roadmap);
        Assert.Equal("roadmap-app", roadmap.Id);
        Assert.Equal("App de roadmaps", roadmap.Title);
    }
}
