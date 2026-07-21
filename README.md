<div align="center">

<h1>📚 API Laboratorio — Gestión de Alumnos</h1>

<p>
API REST desarrollada en <strong>C# / ASP.NET Core</strong> con <strong>Arquitectura Limpia</strong> para la gestión de alumnos y sus cursos.<br/>
Conecta a <strong>SQL Server</strong> mediante procedimientos almacenados y expone endpoints documentados con Swagger.
</p>

<img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white" alt="C#" />
<img src="https://img.shields.io/badge/ASP.NET_Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="ASP.NET Core" />
<img src="https://img.shields.io/badge/.NET_8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 8" />
<img src="https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white" alt="SQL Server" />
<img src="https://img.shields.io/badge/Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=white" alt="Swagger" />

</div>

---

## 📋 Descripción

**API Laboratorio** es una API REST para la gestión de alumnos académicos. Permite registrar, actualizar, listar y eliminar alumnos junto con sus cursos y notas asociadas.

El proyecto sigue el patrón de **Arquitectura Limpia** (Clean Architecture), separando claramente las responsabilidades en 4 capas: Presentación, Aplicación, Dominio e Infraestructura.

---

## ✨ Funcionalidades

| Funcionalidad | Descripción |
|---------------|-------------|
| 📝 **Registrar alumno** | Crear alumno con sus cursos y notas |
| ✏️ **Actualizar alumno** | Modificar datos del alumno y sus cursos |
| 📋 **Listar alumnos** | Obtener todos los alumnos registrados |
| 🔍 **Buscar por ID** | Obtener un alumno con todos sus cursos |
| 🗑️ **Eliminar alumno** | Eliminación lógica de alumnos |
| 📊 **Validación de promedio** | El promedio debe ser igual a la suma de notas |
| 🔀 **Transacciones** | Operaciones atómicas con SQL Transactions |

---

## 🏗️ Arquitectura del Proyecto

El proyecto sigue **Clean Architecture** con 4 capas bien definidas:

```
┌─────────────────────────────────────────────────────────┐
│                  API.PRESENTACIÓN                       │
│              (Api.Laboratorio)                          │
│   Controllers ─── Swagger ─── Program.cs (DI)           │
└──────────────────────┬──────────────────────────────────┘
                       │
┌──────────────────────▼──────────────────────────────────┐
│                   APLICACIÓN                            │
│                   (Aplicacion)                           │
│   Servicios ─── DTOs ─── Mappers ─── Casos de Uso      │
└──────────────────────┬──────────────────────────────────┘
                       │
┌──────────────────────▼──────────────────────────────────┐
│                     DOMINIO                             │
│                    (Dominio)                             │
│        Entidades ─── Interfaces (IAlumnoRepositorio)    │
└──────────────────────┬──────────────────────────────────┘
                       │
┌──────────────────────▼──────────────────────────────────┐
│                  INFRAESTRUCTURA                        │
│                 (Infraestructura)                        │
│   ConexionBD ─── AlumnoRepositorio (ADO.NET + SPs)     │
└─────────────────────────────────────────────────────────┘
```

---

## 🗄️ Modelo de Datos

### Entidad Alumno

| Campo | Tipo | Descripción |
|-------|------|-------------|
| `IdAlumno` | int | Identificador único (PK) |
| `Nombres` | string | Nombres del alumno |
| `NroDocumento` | string | Número de documento |
| `Fecha` | DateTime | Fecha de registro |
| `Ciclo` | string | Ciclo académico |
| `Promedio` | decimal | Promedio general |
| `flgEliminado` | bool | Eliminación lógica |

### Entidad AlumnoCurso

| Campo | Tipo | Descripción |
|-------|------|-------------|
| `IdAlumnoCurso` | int | Identificador único (PK) |
| `IdAlumno` | int | FK → Alumno |
| `Curso` | string | Nombre del curso |
| `Nota` | decimal | Nota del curso |
| `FechaRegistro` | DateTime | Fecha de registro |
| `FechaActualizacion` | DateTime | Última actualización |
| `flgEliminado` | bool | Eliminación lógica |
| `flgActualiza` | bool | Flag de actualización |

---

## 📡 API Endpoints

Todos los endpoints están bajo el prefijo `/API/Alumno`.

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| `POST` | `/API/Alumno/Registrar_Alumno` | Registrar nuevo alumno con cursos |
| `POST` | `/API/Alumno/Actualizar_Alumno` | Actualizar alumno y sus cursos |
| `GET` | `/API/Alumno/ListarAlumno` | Listar todos los alumnos |
| `GET` | `/API/Alumno/ListarAlumnoXID?IdAlumno=1` | Obtener alumno por ID con cursos |
| `POST` | `/API/Alumno/EliminarAlumno` | Eliminar alumno (soft delete) |

### Ejemplo de Request — Registrar Alumno

```json
POST /API/Alumno/Registrar_Alumno

{
  "nombres": "Juan Pérez",
  "nroDocumento": "12345678",
  "fecha": "2025-08-01T00:00:00",
  "ciclo": "III",
  "promedio": 16.5,
  "alumnoCurso": [
    {
      "curso": "Programación II",
      "nota": 17,
      "fechaRegistro": "2025-08-01",
      "fechaActualizacion": "2025-08-01"
    },
    {
      "curso": "Base de Datos",
      "nota": 16,
      "fechaRegistro": "2025-08-01",
      "fechaActualizacion": "2025-08-01"
    }
  ]
}
```

### Procedimientos Almacenados

| SP | Descripción |
|----|-------------|
| `usp_Alumno_Insert` | Insertar alumno |
| `usp_Alumno_Update` | Actualizar alumno |
| `usp_Alumno_Delete` | Eliminar alumno |
| `usp_Alumno_Listar` | Listar alumnos (por todos o por ID) |
| `usp_Alumno_Curso_insert` | Insertar curso del alumno |
| `usp_Alumno_Curso_Update` | Actualizar curso del alumno |
| `usp_Alumno_Curso_delete` | Eliminar curso del alumno |

---

## 🛠️ Stack Tecnológico

| Tecnología | Versión | Uso |
|------------|---------|-----|
| [C#](https://learn.microsoft.com/es-es/dotnet/csharp/) | 12 | Lenguaje de programación |
| [ASP.NET Core](https://learn.microsoft.com/es-es/aspnet/core/) | 8.0 | Framework web API |
| [SQL Server](https://www.microsoft.com/es-es/sql-server) | Express | Base de datos relacional |
| [ADO.NET](https://learn.microsoft.com/es-es/dotnet/standard/data/) | — | Acceso a datos (procedimientos almacenados) |
| [Swagger / Swashbuckle](https://swagger.io/) | — | Documentación de API |
| [Visual Studio](https://visualstudio.microsoft.com/) | 2022 | IDE de desarrollo |

---

## 📁 Estructura del Proyecto

```
Api-C-.Net/
├── Api.Laboratorio/                  # Capa de presentación
│   ├── Controllers/
│   │   └── AlumnoController.cs       # Endpoints REST
│   ├── Program.cs                    # Punto de entrada + DI
│   ├── appsettings.json             # Configuración + cadena de BD
│   └── Properties/
│
├── Aplicacion/                       # Capa de aplicación
│   ├── CasosDeUso/
│   │   └── AlumnoCaseUso.cs          # Validaciones de negocio
│   ├── DTO/
│   │   └── AlumnoDTO.cs              # Data Transfer Objects
│   ├── Mappers/
│   │   └── AlumnoMapper.cs           # Mapeo DTO ↔ Entidad
│   └── Servicios/
│       └── AlumnoServicio.cs         # Lógica de negocio
│
├── Dominio/                          # Capa de dominio
│   ├── Entidades/
│   │   ├── Alumno.cs                 # Entidad principal
│   │   └── ResultadoTransaccion.cs   # Resultado genérico
│   └── Interfaces/
│       └── IAlumnoRepositorio.cs     # Contrato del repositorio
│
├── Infraestructura/                  # Capa de infraestructura
│   ├── AlumnoRepositorio.cs          # Implementación con ADO.NET
│   └── ConexionBD.cs                 # Conexión a SQL Server
│
└── POO2_EF_JeanFrancoParadoYarasca.sln  # Solución Visual Studio
```

---

## 📦 Requisitos Previos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) o superior
- [SQL Server Express](https://www.microsoft.com/es-es/sql-server/sql-server-downloads) o superior
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (recomendado)
- [SQL Server Management Studio (SSMS)](https://learn.microsoft.com/es-es/sql/ssms/download-sql-server-management-studio-ssms) (opcional)

---

## 🚀 Instalación y Ejecución

### 1. Clonar el repositorio

```bash
git clone https://github.com/Jeanfranco10/Api-C-.Net.git
cd Api-C-.Net
```

### 2. Configurar la base de datos

1. Abrir SQL Server Management Studio (SSMS)
2. Conectar a tu instancia de SQL Server Express
3. Crear la base de datos `EXAMEN_FINALPOO`
4. Ejecutar los procedimientos almacenados necesarios (7 SPs)

### 3. Configurar la cadena de conexión

Editar `Api.Laboratorio/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "CnxSql": "Data Source=TU_SERVIDOR\\SQLEXPRESS;Initial Catalog=EXAMEN_FINALPOO;User Id=sa;Password=tu_contraseña;TrustServerCertificate=true;"
  }
}
```

### 4. Abrir en Visual Studio

1. Abrir `POO2_EF_JeanFrancoParadoYarasca.sln` en Visual Studio 2022
2. Restaurar paquetes NuGet si es necesario
3. Compilar el proyecto (`Ctrl + Shift + B`)

### 5. Ejecutar

```bash
# Con CLI
dotnet run --project Api.Laboratorio

# O desde Visual Studio
# Presionar F5 o Ctrl+F5
```

El servidor iniciará en `https://localhost:5089/` o `https://localhost:5028/`.

### 6. Swagger UI

Abrir en el navegador:

```
https://localhost:5089/swagger
```

---

## 🔧 Configuración

| Variable | Descripción | Default |
|----------|-------------|---------|
| `CnxSql` | Cadena de conexión a SQL Server | `RONALDO-\SQLEXPRESS` |
| CORS `MILLAVE` | Dominios permitidos | `localhost:5089`, `localhost:5028` |

---

## 👤 Autor

**Jean Franco** — Desarrollo backend en C# / .NET

[GitHub](https://github.com/Jeanfranco10)
