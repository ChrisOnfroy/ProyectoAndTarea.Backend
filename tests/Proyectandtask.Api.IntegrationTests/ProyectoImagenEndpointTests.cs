using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using proyectoandtask.Application.Dtos;

namespace Proyectandtask.Api.IntegrationTests;

[Collection(ApiPostgreSqlCollection.Name)]
public sealed class ProyectoImagenEndpointTests(ApiPostgreSqlFixture fixture)
{
    [Fact]
    public async Task Portada_SoloLaGestionaElPropietario()
    {
        using var propietario = await CreateAuthenticatedClientAsync();
        using var otro = await CreateAuthenticatedClientAsync();
        var fechaInicio = DateTime.UtcNow.Date;
        var create = await propietario.PostAsJsonAsync("/api/v1/proyectos", new
        {
            name = $"Proyecto con portada {Guid.NewGuid():N}",
            fechaInicio,
            fechaFinalizacion = fechaInicio.AddDays(5)
        });
        create.EnsureSuccessStatusCode();
        var proyecto = (await create.Content.ReadFromJsonAsync<ProyectoResponseDto>())!;
        var url = $"/api/v1/proyectos/{proyecto.Id}/imagen";

        var subidaAjena = await SubirAsync(otro, url);
        var borradoAjeno = await otro.DeleteAsync(url);
        var subida = await SubirAsync(propietario, url);

        Assert.Equal(HttpStatusCode.NotFound, subidaAjena.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, borradoAjeno.StatusCode);
        Assert.Equal(HttpStatusCode.OK, subida.StatusCode);
        Assert.NotNull((await subida.Content.ReadFromJsonAsync<ProyectoResponseDto>())!.ImagenUrl);

        var borrado = await propietario.DeleteAsync(url);

        Assert.Equal(HttpStatusCode.NoContent, borrado.StatusCode);
        var final = await propietario.GetFromJsonAsync<ProyectoResponseDto>($"/api/v1/proyectos/{proyecto.Id}");
        Assert.Null(final!.ImagenUrl);
    }

    private static async Task<HttpResponseMessage> SubirAsync(HttpClient client, string url)
    {
        using var form = new MultipartFormDataContent();
        var archivo = new ByteArrayContent([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);
        archivo.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        form.Add(archivo, "archivo", "portada.png");
        return await client.PutAsync(url, form);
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
