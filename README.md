# Sistema de Gestión de Incidencias (Full-Stack .NET 8 & Android Kotlin Nativo)

Este repositorio contiene la solución completa y lista para producción del **Sistema de Gestión de Incidencias**, desarrollada bajo una arquitectura distribuida que consta de un **Backend en C# ASP.NET Core Web API (Clean Architecture)** y un **Frontend Móvil en Android Nativo con Kotlin (MVVM, Coroutines y Retrofit)**.

---

## 📁 ESTRUCTURA DEL PROYECTO Y RUTAS DE ARCHIVOS

### 1. Backend: ASP.NET Core 8 Web API (`backend/IncidenciasApi/`)
Organizado estrictamente en **Clean Architecture (4 capas)**:
```
backend/IncidenciasApi/
├── IncidenciasApi.Dominio/                      # CAPA 1: DOMINIO
│   ├── Entities/Incidencia.cs                   # Entidad principal de Incidencia
│   ├── Enums/EstadoIncidencia.cs                # Enum para estados (Abierta, Resuelta)
│   └── Exceptions/DomainException.cs            # Excepciones de negocio (NotFound, Validation, etc.)
│
├── IncidenciasApi.Aplicacion/                   # CAPA 2: APLICACIÓN
│   ├── DTOs/
│   │   ├── LoginRequestDto.cs                   # DTO petición login
│   │   ├── LoginResponseDto.cs                  # DTO respuesta login con JWT
│   │   ├── IncidenciaDto.cs                     # DTO representación incidencia
│   │   └── CrearIncidenciaDto.cs                # DTOs petición crear/actualizar
│   ├── Interfaces/
│   │   ├── IIncidenciaRepository.cs             # Contrato del repositorio
│   │   ├── IJwtTokenGenerator.cs                # Contrato del generador JWT
│   │   ├── IAuthService.cs                      # Contrato servicio autenticación
│   │   └── IIncidenciaService.cs                # Contrato servicio casos de uso
│   └── Services/
│       ├── AuthService.cs                       # Validación de credenciales
│       └── IncidenciaService.cs                 # Lógica de negocio CRUD
│
├── IncidenciasApi.Infraestructura/              # CAPA 3: INFRAESTRUCTURA
│   ├── Persistence/IncidenciaRepositoryMemory.cs # Persistencia thread-safe en memoria con semillas
│   └── Security/JwtTokenGenerator.cs            # Generación y firma de tokens JWT (HmacSha256)
│
└── IncidenciasApi.Presentacion/                 # CAPA 4: PRESENTACIÓN (API REST)
    ├── Controllers/
    │   ├── AuthController.cs                    # POST /api/auth/login
    │   └── IncidenciasController.cs             # CRUD /api/incidencias ([Authorize])
    ├── Middlewares/
    │   └── ExceptionHandlingMiddleware.cs       # Middleware global de manejo de excepciones
    ├── appsettings.json                         # Configuración JWT y Logging
    ├── Program.cs                               # Contenedor DI, Swagger y configuración JWT Bearer
    └── IncidenciasApi.Presentacion.csproj       # Archivo de proyecto .NET 8
```

### 2. Frontend: App Android Nativa (`app/src/main/`)
Desarrollada en **Kotlin** con arquitectura **MVVM**:
```
app/src/main/
├── AndroidManifest.xml                          # Configuración de permisos e intent-filters
├── java/com/example/examen2_124630113/
│   ├── data/
│   │   ├── local/
│   │   │   └── TokenManager.kt                  # Almacenamiento seguro del JWT (EncryptedSharedPreferences)
│   │   ├── model/
│   │   │   ├── Incidencia.kt                    # Data classes e DTOs de Incidencia
│   │   │   ├── LoginRequest.kt                  # Data class para Login Request
│   │   │   ├── LoginResponse.kt                 # Data class para Login Response
│   │   │   └── Resource.kt                      # Sealed class para UI State (Success, Error, Loading)
│   │   ├── network/
│   │   │   ├── ApiService.kt                    # Interfaz Retrofit
│   │   │   ├── AuthInterceptor.kt              # Interceptor OkHttp (Header Bearer + Captura 401)
│   │   │   ├── RetrofitClient.kt               # Singleton cliente Retrofit + OkHttp
│   │   │   └── SessionManager.kt                # Event Bus LiveData para redirección por 401
│   │   └── repository/
│   │       ├── AuthRepository.kt               # Repositorio de Autenticación
│   │       └── IncidenciaRepository.kt          # Repositorio CRUD de Incidencias
│   └── ui/
│       ├── activity/
│       │   ├── LoginActivity.kt                 # Pantalla de Login
│       │   ├── MainActivity.kt                  # Pantalla de Listado y Acciones
│       │   └── IncidenciaDialogFragment.kt      # Formulario Reutilizable Crear / Editar
│       ├── adapter/
│       │   └── IncidenciaAdapter.kt             # Adapter RecyclerView con ListAdapter + DiffUtil
│       └── viewmodel/
│           ├── LoginViewModel.kt                # ViewModel de Login
│           ├── IncidenciaViewModel.kt           # ViewModel de Incidencias
│           └── ViewModelFactory.kt              # Factory de Inyección de Dependencias
└── res/
    ├── layout/
    │   ├── activity_login.xml                   # Layout pantalla de login
    │   ├── activity_main.xml                    # Layout listado con SwipeRefresh + FAB
    │   ├── item_incidencia.xml                  # CardView ítem con insignias visuales
    │   └── dialog_incidencia.xml                # Layout formulario emergente
    ├── menu/main_menu.xml                       # Menú de Toolbar con opción Cerrar Sesión
    └── values/
        ├── colors.xml                           # Paleta de colores e insignias "Abierta" / "Resuelta"
        └── strings.xml                          # Cadenas de texto internacionalizadas
```

---

## 🚀 PASO A PASO PARA COMPILAR Y EJECUTAR

### Requisitos Previos
- **Backend:** .NET 8.0 SDK instalado (`dotnet --version`).
- **Frontend:** Android Studio Iguana / Ladybug / Meerkat o superior, JDK 17, Android Emulator o Dispositivo Físico Android con depuración USB.

---

### Paso 1: Compilar y Ejecutar la API REST (.NET 8)
1. Abra una terminal en la raíz del proyecto.
2. Inicie la API ejecutando el siguiente comando:
   ```bash
   dotnet run --project backend/IncidenciasApi/IncidenciasApi.Presentacion/IncidenciasApi.Presentacion.csproj
   ```
3. La API iniciará en la URL local:
   - **HTTP:** `http://localhost:5000` o `http://127.0.0.1:5000`
   - **Swagger UI:** `http://localhost:5000/swagger`

---

### Paso 2: Configuración de la URL Base en Android

#### A. Entorno Emulador de Android (Predeterminado)
El emulador de Android utiliza la IP virtual `10.0.2.2` para acceder al `localhost` de la máquina anfitriona.
- En `RetrofitClient.kt`, la dirección configurada por defecto es:
  ```kotlin
  var BASE_URL = "http://10.0.2.2:5000/api/"
  ```
- Se ha incluido `android:usesCleartextTraffic="true"` en `AndroidManifest.xml` para permitir tráfico HTTP en entornos de prueba locales.

#### B. Dispositivo Físico Android (Misma red Wi-Fi)
1. Obtenga la IP local de su computadora en la red local:
   - En Windows (PowerShell/CMD): `ipconfig` (Busque la dirección *IPv4*, ej. `192.168.1.15`).
2. Actualice la variable `BASE_URL` en `RetrofitClient.kt` con la IP obtenida:
   ```kotlin
   var BASE_URL = "http://192.168.1.15:5000/api/"
   ```
3. Asegúrese de que el firewall de Windows o de su sistema no bloquee el puerto `5000`.

---

### Paso 3: Compilar y Ejecutar la Aplicación Android en Android Studio
1. Abra el proyecto en Android Studio.
2. Realice un **Gradle Sync** (`File -> Sync Project with Gradle Files`).
3. Seleccione un emulador (o dispositivo físico) y presione **Run 'app'** (`Shift + F10`).

---

## 🔑 CREDENCIALES DE PRUEBA Y VERIFICACIÓN COMPLETA DE FLUJO

### Credenciales Por Defecto
- **Usuario:** `admin`
- **Contraseña:** `123456`

---

### Pruebas de Endpoints con cURL / Postman

#### 1. Verificación de Seguridad (Petición sin Token -> Deberá retornar HTTP 401 Unauthorized)
```bash
curl -X GET "http://localhost:5000/api/incidencias" -H "accept: application/json"
```
**Respuesta esperada:**
`HTTP/1.1 401 Unauthorized`

#### 2. Autenticación / Login (Obtención de Token JWT)
```bash
curl -X POST "http://localhost:5000/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"usuario": "admin", "contrasena": "123456"}'
```
**Respuesta esperada (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiracion": "2026-03-30T15:30:00Z",
  "usuario": "admin"
}
```

#### 3. Consultar Incidencias con Token Bearer
```bash
curl -X GET "http://localhost:5000/api/incidencias" \
  -H "Authorization: Bearer <PEGA_TU_TOKEN_AQUI>"
```

#### 4. Crear una Nueva Incidencia
```bash
curl -X POST "http://localhost:5000/api/incidencias" \
  -H "Authorization: Bearer <PEGA_TU_TOKEN_AQUI>" \
  -H "Content-Type: application/json" \
  -d '{
    "titulo": "Impresora de oficina sin conexión",
    "descripcion": "La impresora del piso 2 no responde a las solicitudes de red.",
    "estado": "Abierta"
  }'
```

#### 5. Actualizar Estado de Incidencia a "Resuelta"
```bash
curl -X PUT "http://localhost:5000/api/incidencias/1" \
  -H "Authorization: Bearer <PEGA_TU_TOKEN_AQUI>" \
  -H "Content-Type: application/json" \
  -d '{
    "titulo": "Error 500 al iniciar sesión",
    "descripcion": "Los usuarios con rol operador experimentan error interno.",
    "estado": "Resuelta"
  }'
```

#### 6. Eliminar Incidencia
```bash
curl -X DELETE "http://localhost:5000/api/incidencias/1" \
  -H "Authorization: Bearer <PEGA_TU_TOKEN_AQUI>"
```
**Respuesta esperada:** `HTTP/1.1 204 No Content`

---

## 📚 ANÁLISIS TEÓRICO: JWT VS. OAUTH 2.0

| Característica | **JWT (JSON Web Token)** | **OAuth 2.0** |
| :--- | :--- | :--- |
| **Definición** | **Formato de Token estándar RFC 7519**. Es un artefacto digital autocontenido codificado en Base64. | **Marco de Trabajo / Protocolo de Autorización RFC 6749**. Define flujos y roles de delegación. |
| **Propósito Principal** | Transmitir de forma segura afirmaciones (claims) firmadas criptográficamente entre partes. | Permitir que una aplicación de terceros acceda a recursos en nombre de un usuario sin exponer sus credenciales. |
| **Naturaleza** | Es un **estándar de datos/Estructura de Token**. | Es un **protocolo de interacción/Flujo de Autorización**. |
| **Componentes / Estructura** | Formado por 3 partes separadas por puntos: `Header.Payload.Signature`. | Define roles: *Resource Owner*, *Client*, *Authorization Server*, *Resource Server*. |
| **Mecanismo de Verificación** | **Descentralizado/Autocontenido:** La API valida la firma usando su clave secreta o pública sin consultar a la BD. | **Delegado/Centralizado:** Requiere un Servidor de Autorización que emite y valida *Access Tokens* y *Refresh Tokens*. |
| **Casos de Uso Típicos** | Autenticación ligera Stateless entre Cliente Móvil/Web y API Backend única. | Inicio de sesión social ("Inicia sesión con Google/GitHub"), delegación de permisos a aplicaciones de terceros. |

### Relación entre Ambos
> **Punto Clave:** No son tecnologías mutuamente excluyentes. **OAuth 2.0 utiliza frecuentemente JWT** como el formato concreto para representar sus *Access Tokens* e *Identity Tokens* (OIDC). Mientras JWT define *cómo se estructura y firma el token*, OAuth 2.0 define *cómo se solicita, emite, revoca y renueva dicho token*.
