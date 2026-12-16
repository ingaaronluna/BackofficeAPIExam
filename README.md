# BackofficeApi – proyecto preparado

Proyecto base del examen de Tecnologías Web 1 con los cambios de A1, A2, B1, B2, B3, C1 y C3 integrados. La comprobación de C2 se documenta en `pruebas.md`; el endpoint temporal se debe agregar solo para probarlo y retirarse inmediatamente después.

## Requisitos

- .NET SDK 10 (el proyecto base apunta a `net10.0`).
- MySQL.
- Git.
- Herramienta EF: `dotnet tool install --global dotnet-ef`.

## Configuración de secretos

No guardes contraseñas ni claves en `appsettings.json`. Desde la carpeta que contiene `BackofficeApi.csproj`, genera dos claves aleatorias distintas de 32 bytes en Base64 para cifrado y JWT. En PowerShell:

```powershell
$bytes = New-Object byte[] 32
[System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
[Convert]::ToBase64String($bytes)
```

Repite el bloque para obtener otra clave. Guarda los tres valores con Secret Manager:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=backoffice_db;User=backoffice_user;Password=TU_PASSWORD"
dotnet user-secrets set "Cifrado:Clave" "BASE64_CIFRADO"
dotnet user-secrets set "Jwt:Clave" "BASE64_JWT"
dotnet user-secrets list
```

`Properties/launchSettings.json` inicia el entorno `Development`, por lo que ASP.NET Core carga los User Secrets. En otros entornos usa variables de entorno equivalentes, por ejemplo `ConnectionStrings__DefaultConnection`, `Cifrado__Clave`, `Jwt__Clave` y `Cors__Origen`.

## Base de datos y migración

Crea la base y el usuario MySQL con permisos solo sobre esa base. Si partes de una base nueva, genera la migración inicial desde el modelo actualizado y aplícala:

```bash
dotnet ef migrations add Inicial
dotnet ef database update
```

Si ya tienes la tabla `Productos` creada con el esquema anterior, revisa y ejecuta `sql/AgregarCodigoAProducto.sql` sobre una copia de la base. Ese script asigna `LEG-{Id}` a los productos existentes y crea el índice único. El ZIP original no contenía una carpeta `Migrations` ni un snapshot EF; por eso no se presenta una migración EF generada como si hubiera sido compilada. Después de establecer una migración base real, puedes generar y versionar una migración EF incremental con `dotnet ef migrations add AgregarCodigoAProducto`.

## Primer administrador

El POST de `UsuariosController` está protegido para administradores. Para crear el primer administrador en una instalación vacía:
1. Comenta temporalmente `[Authorize(Roles = "Administrador")]` del POST de `UsuariosController`.
2. Crea el usuario con `POST /api/usuarios`.
3. Promueve esa cuenta en MySQL, por ejemplo: `UPDATE Usuarios SET Rol = 'Administrador' WHERE Email = 'admin@correo.com';`.
4. Restaura el atributo y reinicia la API.

## Ejecutar

```bash
dotnet run
```

La configuración de lanzamiento usa `http://localhost:5000`. Swagger está disponible en `/swagger` en Development. El origen CORS se configura en `Cors:Origen` de `appsettings.json` o desde configuración externa.

## Cambios incluidos

- **A1:** `Producto.Codigo`, validación obligatoria y máximo 30 caracteres, índice único en `AppDbContext`, DTOs y servicio.
- **A2:** teléfono descifrado solo para administradores; `null` para usuarios comunes.
- **A3:** no hay secretos en `appsettings.json`; instrucciones de Secret Manager/variables de entorno.
- **B1:** DELETE de productos requiere rol `Administrador`.
- **B2:** GET de usuario compara el ID solicitado con el claim JWT `sub`; administrador puede consultar cualquiera.
- **B3:** CORS lee `Cors:Origen`.
- **C1:** cada respuesta 403 genera un Warning con método, ruta y `cid`.
- **C2:** procedimiento de prueba temporal y retirada en `pruebas.md`.
- **C3:** análisis del archivo de incidentes en `respuestas.md`.

## Verificación

Sigue `pruebas.md` para probar respuestas HTTP, autorización, código único, teléfono, CORS, logs y excepción temporal. No se afirma que el proyecto haya sido compilado o probado en este entorno porque no está instalado el SDK de .NET.
