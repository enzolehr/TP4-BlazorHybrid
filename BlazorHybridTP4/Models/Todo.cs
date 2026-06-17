namespace BlazorHybridTP3.Models;

/// <summary>
/// Modelo que representa una Tarea (Todo) de la API JSONPlaceholder.
/// Endpoint base: https://jsonplaceholder.typicode.com/todos
/// </summary>
public class Todo
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool Completed { get; set; }
}
