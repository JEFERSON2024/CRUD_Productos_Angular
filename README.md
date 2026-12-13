# CRUD de Productos — Angular + ASP.NET Core + MySQL

Proyecto académico de nivel básico/intermedio, organizado en frontend Angular y backend ASP.NET Core Web API. La base de datos es MySQL y puede ejecutarse con MySQL de XAMPP.

## Requisitos

- Windows 10/11 (o sistema compatible).
- XAMPP con MySQL/MariaDB iniciado.
- .NET SDK 8.0.
- Node.js 20.11 o superior y npm.
- Navegador actualizado.

## 1. Crear la base de datos

1. Abra XAMPP y pulse **Start** en MySQL.
2. Entre en `http://localhost/phpmyadmin`.
3. Seleccione **Importar** y cargue `database/01_schema.sql`.
4. Se creará `crud_productos`, las tablas `usuarios` y `productos`, y dos productos de ejemplo.
5. Configuración predeterminada XAMPP: usuario `root`, contraseña vacía y puerto `3306`. Si su MySQL usa otros datos, edite `backend/ProductosApi/appsettings.json`.

> El backend crea automáticamente el usuario administrador inicial si la tabla usuarios está vacía. No es necesario insertar contraseñas manualmente.

## 2. Ejecutar el backend

Abra una terminal en `backend/ProductosApi` y ejecute:

```bash
dotnet restore
dotnet run --urls http://localhost:5080
```

En el primer arranque se crean las tablas mediante Entity Framework si todavía no existen y se registra el usuario de demostración.

**Acceso de demostración:** `admin` / `Admin123!`.

Cambie esta contraseña y configure una cadena de conexión segura antes de publicar el sistema. El usuario de demostración solo se crea cuando no hay usuarios; cambiar la contraseña en el código no modifica un usuario ya creado.

## 3. Ejecutar Angular

En otra terminal:

```bash
cd frontend
npm install
npm start
```

Abra `http://localhost:4200`. El proxy Angular reenvía `/api` al backend en `http://localhost:5080`; mantenga ambos procesos ejecutándose.

## Funcionalidades

- Login y cierre de sesión.
- Guard de Angular y endpoints de productos protegidos con autenticación por cookie.
- Crear, listar, consultar por ID, editar y eliminar productos.
- Validaciones en formularios y en API.
- Respuestas HTTP 200, 201, 204, 400, 401, 403 y 404 según corresponda.
- Cookies de autenticación HttpOnly, SameSite=Strict, expiración deslizante de 30 minutos y Secure cuando se usa HTTPS.
- Protección antifalsificación CSRF: token de solicitud en cookie legible `XSRF-TOKEN` y cabecera `X-XSRF-TOKEN`; la cookie antifalsificación de servidor permanece HttpOnly.
- Servicio Angular, interceptor HTTP, guard de ruta, servicios de negocio e inyección de dependencias.

## Pruebas

Use `backend/ProductosApi/ProductosApi.http` con la extensión REST Client de Visual Studio Code. Para las peticiones POST/PUT/DELETE debe obtener primero el token CSRF y conservar las cookies de la misma sesión. También puede verificar visualmente el CRUD desde la aplicación Angular.

### Flujo de demostración (guion)

1. Abrir `/login` e ingresar con `admin`.
2. Mostrar la tabla inicial con productos de ejemplo.
3. Crear un producto y comprobar que aparece en la tabla.
4. Editar el precio o el stock y guardar.
5. Eliminar un registro y confirmar la actualización del listado.
6. Cerrar sesión e intentar abrir `/productos`; la aplicación debe redirigir al login.

## Estructura

```text
crud-productos-angular-mysql/
├── database/01_schema.sql
├── backend/ProductosApi/
│   ├── Controllers/       # AuthController y ProductosController
│   ├── Data/              # DbContext
│   ├── DTOs/              # Contratos y validación de entrada
│   ├── Models/            # Entidades Producto y Usuario
│   ├── Services/          # Lógica CRUD e interfaz
│   ├── Program.cs
│   ├── appsettings.json
│   └── ProductosApi.http
├── frontend/
│   └── src/app/
│       ├── core/           # Servicios, interceptor y guard
│       └── features/       # Login y Productos
└── README.md
```

## Solución de problemas

- **No conecta a MySQL:** confirme que MySQL está iniciado en XAMPP, el puerto y credenciales coinciden con `appsettings.json`.
- **Error de conexión Angular:** confirme que el backend escucha en el puerto `5080` y que Angular está en `4200`.
- **401 al listar:** la sesión no está iniciada o expiró; vuelva a iniciar sesión.
- **Error CSRF (400):** no borre las cookies del navegador entre la solicitud `/api/auth/csrf` y la operación; use el mismo host (`localhost`) para frontend y backend.
- **Puerto ocupado:** cambie el puerto del backend y actualice `frontend/proxy.conf.json`.

## Nota de despliegue

La configuración está preparada para desarrollo local HTTP. En producción use HTTPS, establezca `SecurePolicy.Always`, secretos mediante variables de entorno/secret manager, contraseñas robustas y políticas de bloqueo/reintentos. No exponga el usuario root de MySQL en un entorno público.
