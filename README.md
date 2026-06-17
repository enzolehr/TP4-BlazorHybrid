# 🌐 Blazor Hybrid TP3 — REST Client con JSONPlaceholder

**Trabajo Práctico N° 3 — REST CLIENT Y FAKE API**  
Instituto Tecnológico de Educación Superior

---

## 📋 Descripción

Aplicación **Blazor Hybrid** (.NET 8) que consume la [JSONPlaceholder Fake API](https://jsonplaceholder.typicode.com/) implementando operaciones CRUD completas (GET, POST, PUT, DELETE) a través de un `HttpClient` configurado con inyección de dependencias.

---

## 🗂️ Estructura del proyecto

```
BlazorHybridTP3/
├── Components/
│   ├── Layout/
│   │   ├── MainLayout.razor          # Layout principal con sidebar de navegación
│   │   └── MainLayout.razor.css      # Estilos escopados del layout
│   ├── Pages/
│   │   ├── Home.razor                # Página de inicio — ruta: /
│   │   ├── Posts.razor               # Gestión de Posts — ruta: /posts
│   │   ├── Users.razor               # Gestión de Usuarios — ruta: /users
│   │   └── Todos.razor               # Gestión de Tareas — ruta: /todos
│   ├── _Imports.razor                # Usings globales para componentes
│   ├── App.razor                     # Componente raíz HTML
│   └── Routes.razor                  # Configuración del router de Blazor
├── Models/
│   ├── Post.cs                       # Modelo Post (id, userId, title, body)
│   ├── User.cs                       # Modelo User (id, name, email, address, company)
│   └── Todo.cs                       # Modelo Todo (id, userId, title, completed)
├── Services/
│   ├── IPostService.cs               # Interfaz del servicio de Posts
│   ├── PostService.cs                # Implementación CRUD para /posts
│   ├── IUserService.cs               # Interfaz del servicio de Usuarios
│   ├── UserService.cs                # Implementación CRUD para /users
│   ├── ITodoService.cs               # Interfaz del servicio de Tareas
│   └── TodoService.cs                # Implementación CRUD para /todos
├── wwwroot/
│   └── css/
│       └── app.css                   # Estilos globales de la aplicación
├── Properties/
│   └── launchSettings.json           # Configuración de ejecución (puertos, HTTPS)
├── appsettings.json                  # Configuración de la aplicación
├── Program.cs                        # Punto de entrada + DI + configuración de HttpClient
└── BlazorHybridTP3.csproj            # Archivo de proyecto .NET 8
```

---

## ⚙️ Requisitos previos

| Herramienta | Versión mínima | Descarga |
|-------------|---------------|----------|
| .NET SDK    | 8.0           | https://dotnet.microsoft.com/download |
| Visual Studio | 2022 (17.8+) | https://visualstudio.microsoft.com/ |
| VS Code + C# Dev Kit | cualquiera | https://code.visualstudio.com/ |

---

## 🚀 Cómo ejecutar

```bash
# 1. Clonar el repositorio
git clone <URL-DEL-REPOSITORIO>
cd TP3-BlazorHybrid/BlazorHybridTP3

# 2. Restaurar dependencias
dotnet restore

# 3. Ejecutar en modo desarrollo
dotnet run

# 4. Abrir en el navegador
# http://localhost:5070
# https://localhost:7070
```

---

## 🔌 HttpClient — Configuración

El `HttpClient` se configura en `Program.cs` usando el patrón `IHttpClientFactory` con cliente **nombrado**:

```csharp
// Program.cs
builder.Services.AddHttpClient("JsonPlaceholder", client =>
{
    client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});
```

Cada servicio recibe el cliente a través del constructor:

```csharp
public PostService(IHttpClientFactory httpClientFactory)
{
    _http = httpClientFactory.CreateClient("JsonPlaceholder");
}
```

---

## 📄 Páginas implementadas

### 🏠 Home — `/`
- Descripción general del proyecto
- Tabla completa de endpoints documentados
- Accesos directos a las tres páginas principales

### 📝 Posts — `/posts`
Gestión completa de publicaciones.

| Método | Endpoint | Status | Descripción |
|--------|----------|--------|-------------|
| `GET`    | `/posts`      | 200 OK       | Lista todos los posts |
| `GET`    | `/posts/{id}` | 200 OK / 404 | Obtiene un post por ID |
| `POST`   | `/posts`      | 201 Created  | Crea un nuevo post |
| `PUT`    | `/posts/{id}` | 200 OK       | Actualiza un post completo |
| `DELETE` | `/posts/{id}` | 200 OK       | Elimina un post |

### 👥 Usuarios — `/users`
Administración de usuarios.

| Método | Endpoint | Status | Descripción |
|--------|----------|--------|-------------|
| `GET`    | `/users`      | 200 OK       | Lista todos los usuarios |
| `GET`    | `/users/{id}` | 200 OK / 404 | Obtiene un usuario por ID |
| `POST`   | `/users`      | 201 Created  | Crea un nuevo usuario |
| `PUT`    | `/users/{id}` | 200 OK       | Actualiza un usuario completo |
| `DELETE` | `/users/{id}` | 200 OK       | Elimina un usuario |

### ✅ Tareas — `/todos`
Control de tareas con filtros por estado.

| Método | Endpoint | Status | Descripción |
|--------|----------|--------|-------------|
| `GET`    | `/todos`      | 200 OK       | Lista todas las tareas |
| `GET`    | `/todos/{id}` | 200 OK / 404 | Obtiene una tarea por ID |
| `POST`   | `/todos`      | 201 Created  | Crea una nueva tarea |
| `PUT`    | `/todos/{id}` | 200 OK       | Actualiza una tarea completa |
| `DELETE` | `/todos/{id}` | 200 OK       | Elimina una tarea |

---

## 🏗️ Arquitectura

```
Componente Blazor (.razor)
        │
        │ @inject IXxxService
        ▼
  Interface IXxxService
        │
        ▼
  XxxService (implementación)
        │
        │ IHttpClientFactory.CreateClient("JsonPlaceholder")
        ▼
  HttpClient
        │ BaseAddress: https://jsonplaceholder.typicode.com/
        ▼
  JSONPlaceholder REST API
```

**Patrón utilizado:** Inyección de Dependencias (DI) con interfaces → bajo acoplamiento y alta testabilidad.

---

## 🔐 Autenticación

JSONPlaceholder es una API pública que **no requiere autenticación** para ninguna operación. No se envían API Keys ni tokens.

Para referencias futuras, si se migrara a una API con autenticación, el patrón sería:

```csharp
client.DefaultRequestHeaders.Authorization =
    new AuthenticationHeaderValue("Bearer", "TU_TOKEN_AQUI");
```

---

## 🔒 HTTP vs HTTPS

La API JSONPlaceholder utiliza **HTTPS** (`https://jsonplaceholder.typicode.com/`).  
Razones:
- Cifrado TLS de datos en tránsito
- Integridad de la comunicación
- Autenticación del servidor (certificado SSL)
- Requisito de navegadores modernos (Mixed Content)

---

## 🛠️ Tecnologías utilizadas

| Tecnología | Uso |
|------------|-----|
| .NET 8 / ASP.NET Core | Framework principal |
| Blazor (Interactive Server) | Renderizado de componentes en tiempo real |
| `IHttpClientFactory` | Gestión del ciclo de vida de HttpClient |
| `System.Net.Http.Json` | Serialización/deserialización JSON |
| JSONPlaceholder | Fake REST API para pruebas |

---

## 👤 Autor

Trabajo Práctico N° 3 — Materia: Desarrollo de Aplicaciones  
Instituto Tecnológico de Educación Superior  
Año: 2025
