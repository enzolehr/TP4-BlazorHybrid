using System.Net.Http.Json;
using BlazorHybridTP3.Models;

namespace BlazorHybridTP3.Services;

/// <summary>
/// Implementación del servicio de Tareas (Todos).
/// Utiliza IHttpClientFactory para obtener el cliente "JsonPlaceholder"
/// configurado en Program.cs con BaseAddress = https://jsonplaceholder.typicode.com/
/// </summary>
public class TodoService : ITodoService
{
    private readonly HttpClient _http;
    private const string Endpoint = "todos";

    public TodoService(IHttpClientFactory httpClientFactory)
    {
        _http = httpClientFactory.CreateClient("JsonPlaceholder");
    }

    // ─── GET /todos ───────────────────────────────────────────────────────────
    /// <summary>
    /// HTTP GET https://jsonplaceholder.typicode.com/todos
    /// Status esperado: 200 OK
    /// Response: Array JSON de 200 tareas
    /// </summary>
    public async Task<List<Todo>> GetAllAsync()
    {
        try
        {
            var result = await _http.GetFromJsonAsync<List<Todo>>(Endpoint);
            return result ?? new List<Todo>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[TodoService] Error en GetAllAsync: {ex.Message}");
            return new List<Todo>();
        }
    }

    // ─── GET /todos/{id} ──────────────────────────────────────────────────────
    /// <summary>
    /// HTTP GET https://jsonplaceholder.typicode.com/todos/{id}
    /// Status esperado: 200 OK | 404 Not Found
    /// Response: Objeto JSON de la tarea con el ID solicitado
    /// </summary>
    public async Task<Todo?> GetByIdAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<Todo>($"{Endpoint}/{id}");
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[TodoService] Error en GetByIdAsync({id}): {ex.Message}");
            return null;
        }
    }

    // ─── POST /todos ──────────────────────────────────────────────────────────
    /// <summary>
    /// HTTP POST https://jsonplaceholder.typicode.com/todos
    /// Header enviado: Content-Type: application/json
    /// Status esperado: 201 Created
    /// Response: Objeto JSON de la tarea creada con id asignado (201 en fake API)
    /// </summary>
    public async Task<Todo?> CreateAsync(Todo todo)
    {
        try
        {
            var response = await _http.PostAsJsonAsync(Endpoint, todo);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Todo>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[TodoService] Error en CreateAsync: {ex.Message}");
            return null;
        }
    }

    // ─── PUT /todos/{id} ──────────────────────────────────────────────────────
    /// <summary>
    /// HTTP PUT https://jsonplaceholder.typicode.com/todos/{id}
    /// Header enviado: Content-Type: application/json
    /// Status esperado: 200 OK
    /// Response: Objeto JSON de la tarea con todos los campos actualizados
    /// </summary>
    public async Task<Todo?> UpdateAsync(int id, Todo todo)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"{Endpoint}/{id}", todo);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Todo>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[TodoService] Error en UpdateAsync({id}): {ex.Message}");
            return null;
        }
    }

    // ─── DELETE /todos/{id} ───────────────────────────────────────────────────
    /// <summary>
    /// HTTP DELETE https://jsonplaceholder.typicode.com/todos/{id}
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
            Console.WriteLine($"[TodoService] Error en DeleteAsync({id}): {ex.Message}");
            return false;
        }
    }
}
