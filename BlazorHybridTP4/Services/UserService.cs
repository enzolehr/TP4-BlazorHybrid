using System.Net.Http.Json;
using BlazorHybridTP3.Models;

namespace BlazorHybridTP3.Services;

/// <summary>
/// Implementación del servicio de Usuarios.
/// Utiliza IHttpClientFactory para obtener el cliente "JsonPlaceholder"
/// configurado en Program.cs con BaseAddress = https://jsonplaceholder.typicode.com/
/// </summary>
public class UserService : IUserService
{
    private readonly HttpClient _http;
    private const string Endpoint = "users";

    public UserService(IHttpClientFactory httpClientFactory)
    {
        _http = httpClientFactory.CreateClient("JsonPlaceholder");
    }

    // ─── GET /users ───────────────────────────────────────────────────────────
    /// <summary>
    /// HTTP GET https://jsonplaceholder.typicode.com/users
    /// Status esperado: 200 OK
    /// Response: Array JSON de 10 usuarios
    /// </summary>
    public async Task<List<User>> GetAllAsync()
    {
        try
        {
            var result = await _http.GetFromJsonAsync<List<User>>(Endpoint);
            return result ?? new List<User>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[UserService] Error en GetAllAsync: {ex.Message}");
            return new List<User>();
        }
    }

    // ─── GET /users/{id} ──────────────────────────────────────────────────────
    /// <summary>
    /// HTTP GET https://jsonplaceholder.typicode.com/users/{id}
    /// Status esperado: 200 OK | 404 Not Found
    /// Response: Objeto JSON del usuario con el ID solicitado
    /// </summary>
    public async Task<User?> GetByIdAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<User>($"{Endpoint}/{id}");
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[UserService] Error en GetByIdAsync({id}): {ex.Message}");
            return null;
        }
    }

    // ─── POST /users ──────────────────────────────────────────────────────────
    /// <summary>
    /// HTTP POST https://jsonplaceholder.typicode.com/users
    /// Header enviado: Content-Type: application/json
    /// Status esperado: 201 Created
    /// Response: Objeto JSON del usuario creado con id asignado
    /// </summary>
    public async Task<User?> CreateAsync(User user)
    {
        try
        {
            var response = await _http.PostAsJsonAsync(Endpoint, user);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<User>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[UserService] Error en CreateAsync: {ex.Message}");
            return null;
        }
    }

    // ─── PUT /users/{id} ──────────────────────────────────────────────────────
    /// <summary>
    /// HTTP PUT https://jsonplaceholder.typicode.com/users/{id}
    /// Header enviado: Content-Type: application/json
    /// Status esperado: 200 OK
    /// Response: Objeto JSON del usuario con todos los campos actualizados
    /// </summary>
    public async Task<User?> UpdateAsync(int id, User user)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"{Endpoint}/{id}", user);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<User>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[UserService] Error en UpdateAsync({id}): {ex.Message}");
            return null;
        }
    }

    // ─── DELETE /users/{id} ───────────────────────────────────────────────────
    /// <summary>
    /// HTTP DELETE https://jsonplaceholder.typicode.com/users/{id}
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
            Console.WriteLine($"[UserService] Error en DeleteAsync({id}): {ex.Message}");
            return false;
        }
    }
}
