# BackofficeApi (base limpia)

API del backoffice de Tecnologías web 1, reconstruida solo con lo visto en los codelabs:
EF Core + MySQL, Secret Manager, hash de contraseñas, cifrado AES-GCM del teléfono, JWT con roles,
CORS, límite de peticiones, Serilog, middleware de contexto y manejo global de errores.

## Requisitos
.NET 10 SDK, MySQL, Git, `dotnet-ef` (`dotnet tool install --global dotnet-ef`).

## Puesta en marcha
1. Base de datos (una sola vez, como root):
   ```sql
   CREATE DATABASE backoffice_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
   CREATE USER 'backoffice_user'@'localhost' IDENTIFIED BY 'SU_CLAVE';
   GRANT ALL PRIVILEGES ON backoffice_db.* TO 'backoffice_user'@'localhost';
   FLUSH PRIVILEGES;
   ```
2. Secretos. Ejecuta los comandos dentro de la carpeta del proyecto
   (donde está `BackofficeApi.csproj`), que ya trae su `UserSecretsId`.

   Genera **dos claves distintas** (una para `Cifrado:Clave` y otra para `Jwt:Clave`) ejecutando
   este script en PowerShell dos veces; cada ejecución imprime una clave aleatoria de 32 bytes en Base64:
   ```powershell
   $bytes = New-Object byte[] 32
   [System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
   [Convert]::ToBase64String($bytes)
   ```
   Guarda los secretos reemplazando `SU_CLAVE`, `CLAVE_CIFRADO` y `CLAVE_JWT`:
   ```powershell
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1;Port=3306;Database=backoffice_db;User=backoffice_user;Password=SU_CLAVE;SslMode=None;AllowPublicKeyRetrieval=True;"
   dotnet user-secrets set "Cifrado:Clave" "CLAVE_CIFRADO"
   dotnet user-secrets set "Jwt:Clave" "CLAVE_JWT"
   ```
   Comprueba que quedaron guardados con `dotnet user-secrets list`.

   > Los secretos solo se cargan en el entorno `Development`, que ya viene configurado en
   > `Properties/launchSettings.json`. Si falta ese archivo, `dotnet run` falla con
   > "Falta la cadena de conexión DefaultConnection".
3. Migración inicial y base:
   ```bash
   dotnet ef migrations add Inicial
   dotnet ef database update
   ```
4. Primer administrador. Como crear usuarios exige ser administrador, la primera vez:
   - Comenta temporalmente `[Authorize(Roles = "Administrador")]` del `POST` de `UsuariosController`.
   - Crea el usuario con `POST /api/usuarios`.
   - Promuévelo: `UPDATE Usuarios SET Rol = 'Administrador' WHERE Email = 'ana@correo.com';`
   - Restaura el atributo.
5. `dotnet run` (escucha en `http://localhost:5000`) y prueba con:
   - **Swagger**: abre http://localhost:5000/swagger, llama a `POST /api/Auth/login`, copia el token,
     pulsa **Authorize** y pégalo (sin escribir "Bearer").
   - **`backoffice.http`**: desde VS Code (extensión REST Client) o Visual Studio.

## Estructura
- `Models/`, `Data/AppDbContext.cs`: entidades Categoria, Producto (con `Activo`), Usuario.
- `Dtos/`, `Services/`, `Controllers/`: Auth, Categorias, Productos, Usuarios.
- `Middleware/`: `ContextoPeticionMiddleware` (cid, IP, huella, duración) y `ManejadorGlobalExcepciones`.
- Logs en `logs/` (ignorado por Git).

## Reglas de acceso
| Endpoint | Acceso |
|---|---|
| POST /api/auth/login | Público, 5 intentos/min por IP (429) |
| GET categorías y productos | Autenticado |
| Crear/editar/eliminar categoría, crear producto | Administrador |
| DELETE producto (baja lógica) | Autenticado (el examen pide restringirlo al administrador) |
| GET /api/usuarios, POST /api/usuarios | Administrador |
| GET /api/usuarios/{id} | Autenticado (el examen pide limitarlo al propio usuario o al administrador) |
