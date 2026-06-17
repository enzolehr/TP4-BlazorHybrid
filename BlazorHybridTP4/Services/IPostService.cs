using BlazorHybridTP3.Models;

namespace BlazorHybridTP3.Services;

/// <summary>
/// Contrato del servicio para operaciones CRUD sobre Posts.
/// Consume los endpoints: https://jsonplaceholder.typicode.com/posts
/// </summary>
public interface IPostService
{
    /// <summary>GET /posts — Obtiene todos los posts.</summary>
    Task<List<Post>> GetAllAsync();

    /// <summary>GET /posts/{id} — Obtiene un post por ID.</summary>
    Task<Post?> GetByIdAsync(int id);

    /// <summary>POST /posts — Crea un nuevo post.</summary>
    Task<Post?> CreateAsync(Post post);

    /// <summary>PUT /posts/{id} — Actualiza un post completo.</summary>
    Task<Post?> UpdateAsync(int id, Post post);

    /// <summary>DELETE /posts/{id} — Elimina un post.</summary>
    Task<bool> DeleteAsync(int id);
}
