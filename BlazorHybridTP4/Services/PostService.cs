using System.Net.Http.Json;
using BlazorHybridTP3.Models;

namespace BlazorHybridTP3.Services;

/// <summary>
/// Implementación del servicio de Posts.
/// Utiliza IHttpClientFactory para obtener el cliente "JsonPlaceholder"
/// configurado en Program.cs con BaseAddress = https://jsonplaceholder.typicode.com/
/// </summary>
public class PostService : IPostService
{
    private readonly HttpClient _http;
    private const string Endpoint = "posts";

    public PostService(IHttpClientFactory httpClientFactory)
    {
        // Obtiene el cliente nombrado registrado en Program.cs
        _http = httpClientFactory.CreateClient("JsonPlaceholder");
    }

    // ─── GET /posts ───────────────────────────────────────────────────────────
    /// <summary>
    /// HTTP GET https://jsonplaceholder.typicode.com/posts
    /// Status esperado: 200 OK
    /// Response: Array JSON de 100 posts
    /// </summary>
    public async Task<List<Post>> GetAllAsync()
    {
        try
        {
            var result = await _http.GetFromJsonAsync<List<Post>>(Endpoint);
            return result ?? new List<Post>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[PostService] Error en GetAllAsync: {ex.Message}");
            return new List<Post>();
        }
    }

    // ─── GET /posts/{id} ──────────────────────────────────────────────────────
    /// <summary>
    /// HTTP GET https://jsonplaceholder.typicode.com/posts/{id}
    /// Status esperado: 200 OK | 404 Not Found
    /// Response: Objeto JSON del post con el ID solicitado
    /// </summary>
    public async Task<Post?> GetByIdAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<Post>($"{Endpoint}/{id}");
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[PostService] Error en GetByIdAsync({id}): {ex.Message}");
            return null;
        }
    }

    // ─── POST /posts ──────────────────────────────────────────────────────────
    /// <summary>
    /// HTTP POST https://jsonplaceholder.typicode.com/posts
    /// Header enviado: Content-Type: application/json
    /// Status esperado: 201 Created
    /// Response: Objeto JSON del post creado con id asignado (101 en fake API)
    /// </summary>
    public async Task<Post?> CreateAsync(Post post)
    {
        try
        {
            var response = await _http.PostAsJsonAsync(Endpoint, post);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Post>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[PostService] Error en CreateAsync: {ex.Message}");
            return null;
        }
    }

    // ─── PUT /posts/{id} ──────────────────────────────────────────────────────
    /// <summary>
    /// HTTP PUT https://jsonplaceholder.typicode.com/posts/{id}
    /// Header enviado: Content-Type: application/json
    /// Status esperado: 200 OK
    /// Response: Objeto JSON del post con todos los campos actualizados
    /// </summary>
    public async Task<Post?> UpdateAsync(int id, Post post)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"{Endpoint}/{id}", post);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Post>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[PostService] Error en UpdateAsync({id}): {ex.Message}");
            return null;
        }
    }

    // ─── DELETE /posts/{id} ───────────────────────────────────────────────────
    /// <summary>
    /// HTTP DELETE https://jsonplaceholder.typicode.com/posts/{id}
    /// Status esperado: 200 OK (body vacío: {})
    /// </summary>
    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var response = await _http.DeleteAsync($"{Endpoint}/{id}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[PostService] Error en DeleteAsync({id}): {ex.Message}");
            return false;
        }
    }
}
