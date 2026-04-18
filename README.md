<<<<<<< HEAD
# 📝 Task Management App

Aplicación **full‑stack** para la gestión de tareas, desarrollada como prueba técnica, que implementa un **CRUD completo** con autenticación JWT, frontend en **React** y backend en **ASP.NET Core**.

---

## 🚀 Tecnologías utilizadas

### Backend

* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* JWT Bearer Authentication
* Arquitectura en capas (Clean Architecture)

### Frontend

* React (Vite)
* JavaScript (ES6+)
* Fetch API
* HTML / CSS inline

---

## 🏗️ Arquitectura

El proyecto sigue una **arquitectura por capas**, lo que facilita el mantenimiento, la escalabilidad y las pruebas:

* **API**: Controladores y configuración
* **Application**: Servicios y DTOs
* **Domain**: Entidades y contratos
* **Infrastructure**: Persistencia, EF Core y repositorios

> Las reglas de negocio están desacopladas de la base de datos y del framework.

---

## 🔐 Autenticación y Seguridad

* Autenticación mediante **JWT**
* Endpoints protegidos con `[Authorize]`
* El token se envía desde React usando el header:

  ```http
  Authorization: Bearer <token>
  ```

---

## 📋 Funcionalidades

### ✔ Gestión de tareas (CRUD)

* Crear tareas
* Listar tareas
* Editar estado de tareas
* Eliminar tareas

### ✔ Estados de tarea

* Pendiente
* En progreso
* Completada

### ✔ UI

* Tabla dinámica
* Estados con colores
* Acciones en línea (editar / eliminar)
* Sin recarga de página

---

## 🧠 Decisiones técnicas destacadas

* Uso de `Include()` en EF Core para cargar relaciones y evitar errores de referencia nula.
* Manejo explícito de errores HTTP en el frontend.
* Uso de `useState` en lugar de Redux por simplicidad y alcance del proyecto.
* Separación clara de responsabilidades entre capas.

---

## 🛠️ Configuración del proyecto

### Backend

1. Configurar cadena de conexión en `appsettings.json`
2. Ejecutar migraciones:

   ```bash
   dotnet ef database update
   ```
3. Iniciar la API:

   ```bash
   dotnet run
   ```

La API se ejecuta por defecto en:

```
http://localhost:5257
```

---

### Frontend

1. Instalar dependencias:

   ```bash
   npm install
   ```
2. Iniciar React:

   ```bash
   npm run dev
   ```

Frontend disponible en:

```
http://localhost:5173
```

---

## 🧪 Pruebas

* Endpoints probados con **Postman** y **Swagger**
* Flujo completo probado desde React

---

## 📌 Posibles mejoras

* Validaciones más robustas
* Manejo global de errores
* Paginación y filtros
* Roles de usuario
* Tests unitarios y de integración

---

## 👨‍💻 Autor

**Davey**
Desarrollador Full‑Stack

---

✅ Proyecto desarrollado como **prueba técnica**, demostrando integración frontend‑backend, seguridad y buenas prácticas de desarrollo.
=======
# gestor-tareas-react-csharp
>>>>>>> 6cff13b1da613cd8b5255b8e2c4f8a26b69fe46f
