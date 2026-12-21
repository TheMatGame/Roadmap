using System.Text.Json;
using Xunit;

namespace Roadmaps.Core.Tests;

// Ejemplos de xUnit. Cuando los entiendas, puedes borrar este archivo.
public class EjemplosXunitTests
{
    // [Fact]: un test sin parámetros. Estructura típica: preparar, ejecutar, comprobar.
    [Fact]
    public void Add_AñadeElElementoALaLista()
    {
        var fases = new List<string>();

        fases.Add("Fase 1");

        Assert.Single(fases);
        Assert.Equal("Fase 1", fases[0]); // primero el valor esperado, luego el real
    }

    // [Theory]: el mismo test se ejecuta una vez por cada [InlineData].
    [Theory]
    [InlineData("", true)]
    [InlineData("   ", true)]
    [InlineData("Aprender C#", false)]
    public void IsNullOrWhiteSpace_DetectaTitulosVacios(string titulo, bool esperado)
    {
        Assert.Equal(esperado, string.IsNullOrWhiteSpace(titulo));
    }

    // Assert.Throws: comprueba que el código lanza esa excepción.
    [Fact]
    public void Deserialize_ConJsonInvalido_LanzaJsonException()
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Roadmap>("esto no es json"));
    }
}

// xUnit crea una instancia nueva de la clase para cada test:
// el constructor equivale a @BeforeEach de JUnit, y Dispose a @AfterEach.
public class EjemploPreparacionYLimpiezaTests : IDisposable
{
    private readonly string _ruta = Path.GetTempFileName();

    public EjemploPreparacionYLimpiezaTests()
    {
        File.WriteAllText(_ruta, """{ "title": "Mi roadmap" }""");
    }

    [Fact]
    public void ElArchivoTemporalContieneElTitulo()
    {
        Assert.Contains("Mi roadmap", File.ReadAllText(_ruta));
    }

    public void Dispose() => File.Delete(_ruta);
}
