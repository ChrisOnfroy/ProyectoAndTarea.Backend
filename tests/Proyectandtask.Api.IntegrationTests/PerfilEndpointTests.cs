using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using proyectoandtask.Application.Dtos;
using Proyectoandtask.Application.Interfaces;

namespace Proyectandtask.Api.IntegrationTests;

[Collection(ApiPostgreSqlCollection.Name)]
public sealed class PerfilEndpointTests(ApiPostgreSqlFixture fixture)
{
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    private FakeAlmacenImagenes Almacen =>
        (FakeAlmacenImagenes)fixture.Factory.Services.GetRequiredService<IAlmacenImagenes>();

    [Fact]
    public async Task FotoDePerfil_SeSubeSeReemplazaYSeElimina()
    {
        using var client = await CreateAuthenticatedClientAsync();

        var primera = await SubirAsync(client, Png);
        var segunda = await SubirAsync(client, Png);

        Assert.Equal(HttpStatusCode.OK, primera.StatusCode);
        Assert.Equal(HttpStatusCode.OK, segunda.StatusCode);
        var perfilInicial = (await primera.Content.ReadFromJsonAsync<PerfilResponseDto>())!;
        var perfilFinal = (await segunda.Content.ReadFromJsonAsync<PerfilResponseDto>())!;
        var rutaInicial = Ruta(perfilInicial.FotoUrl!);
        var rutaFinal = Ruta(perfilFinal.FotoUrl!);
        Assert.False(Almacen.Archivos.ContainsKey(rutaInicial));
        Assert.True(Almacen.Archivos.ContainsKey(rutaFinal));

        var delete = await client.DeleteAsync("/api/v1/perfil/foto");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.False(Almacen.Archivos.ContainsKey(rutaFinal));
        var perfil = await client.GetFromJsonAsync<PerfilResponseDto>("/api/v1/perfil");
        Assert.Null(perfil!.FotoUrl);
    }

    [Fact]
    public async Task FotoDePerfil_RechazaArchivoQueNoEsImagen()
    {
        using var client = await CreateAuthenticatedClientAsync();

        var response = await SubirAsync(client, "no es una imagen"u8.ToArray());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var perfil = await client.GetFromJsonAsync<PerfilResponseDto>("/api/v1/perfil");
        Assert.Null(perfil!.FotoUrl);
    }

    [Fact]
    public async Task Perfil_SinAutenticacion_DevuelveUnauthorized()
    {
        using var client = fixture.Factory.CreateClient();

        var response = await client.GetAsync("/api/v1/perfil");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static string Ruta(string url) => new Uri(url).AbsolutePath.TrimStart('/');

    private static async Task<HttpResponseMessage> SubirAsync(HttpClient client, byte[] bytes)
    {
        using var form = new MultipartFormDataContent();
        var archivo = new ByteArrayContent(bytes);
        archivo.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        form.Add(archivo, "archivo", "foto.png");
        return await client.PutAsync("/api/v1/perfil/foto", form);
    }

    private async Task<HttpClient> CreateAuthenticatedClientAsync()
    {
        var client = fixture.Factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/v1/auth/register", new
        {
            userName = $"tester-{Guid.NewGuid():N}",
            email = $"{Guid.NewGuid():N}@example.com",
            password = "Integration_Test!Pass123"
        });
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            document.RootElement.GetProperty("accessToken").GetString());
        return client;
    }
}
