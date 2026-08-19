# 👥 Guía de Usuario y Desarrollo React - AsisYa

Manual de uso de la aplicación web y arquitectura del frontend en **React 18 + Vite + TailwindCSS**.

---

## 🔐 1. Inicio de Sesión (JWT Auth)

- **URL:** `http://localhost:3000`
- **Usuario:** `admin@asisya.com`
- **Contraseña:** `admin123`

```mermaid
sequenceDiagram
    actor Usuario
    participant React as 🌐 Dashboard React
    participant API as ⚙️ API .NET 8
    
    Usuario->>React: Ingresa Credenciales
    React->>API: POST /api/v1/Auth/login
    API-->>React: Retorna JWT Token
    React-->>Usuario: Muestra Dashboard Principal
```

---

## 🛠️ 2. Módulos del Dashboard

1. **Gestión de Proveedores (`Proveedores 👥`):** CRUD completo para dar de alta, editar ubicación GPS y cambiar disponibilidad de proveedores.
2. **Simulador y Asignación (`Simulador y Vivo ⚡`):** Calcula el proveedor óptimo mediante el algoritmo multi-criterio.
3. **Seguimiento de Casos (`Seguimiento de Casos 📡`):** Avanza el ciclo de asistencia (`Asignado` $\rightarrow$ `En Camino` $\rightarrow$ `En Sitio` $\rightarrow$ `Servicio Cerrado`).

---

## 🎨 3. Filtros Inteligentes por Estado (100% en Español)

En la barra superior de la pantalla de seguimiento se incluyen filtros con recarga en tiempo real desde PostgreSQL:
- **`Casos de Hoy 📅`**: Muestra casos activos arriba y cerrados de hoy al final.
- **`Sólo Activos 🟢`**: Oculta servicios cerrados para no generar confusión visual.
- **`1. Asignados`**, **`2. En Camino 🚚`**, **`3. En Sitio 📍`**, **`4. Cerrados ✅`**, **`Cancelados ❌`**.
- **`Histórico Completo 📜`**: Muestra todos los días anteriores.
