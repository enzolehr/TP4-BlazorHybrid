namespace BlazorHybridTP3.Models;

/// <summary>
/// Modelo que representa un Post de la API JSONPlaceholder.
/// Endpoint base: https://jsonplaceholder.typicode.com/posts
/// </summary>
public class Post
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
}
