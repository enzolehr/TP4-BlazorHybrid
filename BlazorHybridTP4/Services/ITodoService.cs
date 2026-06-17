using BlazorHybridTP3.Models;

namespace BlazorHybridTP3.Services;

/// <summary>
/// Contrato del servicio para operaciones CRUD sobre Tareas (Todos).
/// Consume los endpoints: https://jsonplaceholder.typicode.com/todos
/// </summary>
public interface ITodoService
{
    /// <summary>GET /todos — Obtiene todas las tareas.</summary>
    Task<List<Todo>> GetAllAsync();

    /// <summary>GET /todos/{id} — Obtiene una tarea por ID.</summary>
    Task<Todo?> GetByIdAsync(int id);

    /// <summary>POST /todos — Crea una nueva tarea.</summary>
    Task<Todo?> CreateAsync(Todo todo);

    /// <summary>PUT /todos/{id} — Actualiza una tarea completa.</summary>
    Task<Todo?> UpdateAsync(int id, Todo todo);

    /// <summary>DELETE /todos/{id} — Elimina una tarea.</summary>
    Task<bool> DeleteAsync(int id);
}
