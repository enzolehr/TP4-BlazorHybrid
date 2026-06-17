using BlazorHybridTP3.Models;

namespace BlazorHybridTP3.Services;

/// <summary>
/// Contrato del servicio para operaciones sobre Usuarios.
/// Consume los endpoints: https://jsonplaceholder.typicode.com/users
/// </summary>
public interface IUserService
{
    /// <summary>GET /users — Obtiene todos los usuarios.</summary>
    Task<List<User>> GetAllAsync();

    /// <summary>GET /users/{id} — Obtiene un usuario por ID.</summary>
    Task<User?> GetByIdAsync(int id);

    /// <summary>POST /users — Crea un nuevo usuario.</summary>
    Task<User?> CreateAsync(User user);

    /// <summary>PUT /users/{id} — Actualiza un usuario completo.</summary>
    Task<User?> UpdateAsync(int id, User user);

    /// <summary>DELETE /users/{id} — Elimina un usuario.</summary>
    Task<bool> DeleteAsync(int id);
}
