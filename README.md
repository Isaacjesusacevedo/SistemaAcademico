# 🎓 Sistema Académico

Sistema web para la gestión de información académica básica, desarrollado con **ASP.NET Core (Razor Pages)**. Permite administrar **Alumnos** y **Carreras** mediante una interfaz sencilla e intuitiva, con validaciones robustas y una arquitectura por capas que facilita su evolución hacia una base de datos persistente.

---

## 📌 Características principales

- **Gestión de Alumnos**:  
  - Alta, baja, modificación y listado de estudiantes.  
  - Datos: Nombre, Apellido, DNI, Email, Fecha de Nacimiento.  
  - Validaciones en todos los campos (requeridos, formato de email, etc.).

- **Gestión de Carreras**:  
  - ABM completo de carreras.  
  - Campos: Nombre (5-20 caracteres), Duración en años (1-7), Título otorgado (5-20 caracteres), Modalidad.  
  - Validaciones con Data Annotations.

- **Almacenamiento en memoria** con carga inicial desde archivos JSON (semilla de datos).  
- **Arquitectura en capas** (Models, Data, Servicio, AccesoDatos, Repositorios, Helpers) para mantener el código organizado y escalable.  
- **Interfaz responsiva** con temas básicos de Bootstrap (incluido por defecto en plantillas de Razor Pages).

---

## 🛠️ Tecnologías utilizadas

| Tecnología | Detalle |
| :--- | :--- |
| **Framework** | ASP.NET Core (Razor Pages) |
| **Lenguaje** | C# |
| **Versión de .NET** | .NET 6 o superior (usa `DateOnly`) |
| **Almacenamiento** | En memoria (listas estáticas) + archivos `.json` para datos iniciales |
| **Validaciones** | Data Annotations (`Required`, `StringLength`, `Range`, `EmailAddress`) |
| **Estilo visual** | Bootstrap 5 (incluido en la plantilla) |
| **Control de versiones** | Git + GitHub |

---

## 📂 Estructura del proyecto
