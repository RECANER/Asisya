# 🏗️ Arquitectura y Roadmap del Sistema - AsisYa

Este documento detalla la arquitectura de software, patrones de diseño, motor de optimización multi-criterio y la máquina de estados del ciclo de asistencia.

---

## 🏛️ 1. Arquitectura Clean Architecture + CQRS

El backend está desarrollado sobre **.NET 8** con **Clean Architecture** y patrón **CQRS** vía **MediatR**:

```mermaid
graph TD
    User([👤 Usuario / Operador]) -->|React 18 / HTTP| Presentation[🌐 ProviderOptimizer.Api]
    Presentation -->|MediatR Commands & Queries| Application[⚙️ ProviderOptimizer.Application]
    Application -->|Entidades y Reglas de Negocio| Domain[💎 ProviderOptimizer.Domain]
    Infrastructure[🗄️ ProviderOptimizer.Infrastructure] -->|Implementa Repositorios| Application
    Infrastructure -->|EF Core & PostGIS| PostgreSQL[(🐘 PostgreSQL - asisya_providers_db)]
    Infrastructure -->|Distrib. Locking| Redis[(⚡ Redis Cache)]
```

---

## 🔄 2. Máquina de Estados del Ciclo de Asistencia

Cada caso en PostgreSQL sigue este flujo de estados con auditoría en `case_status_logs`:

```mermaid
stateDiagram-v2
    [*] --> Assigned: Caso Creado y Notificado vía Webhook/SMS
    Assigned --> EnRoute: 2. En Camino a Cliente (Unidad en Trayecto)
    EnRoute --> Arrived: 3. En Sitio Atendiendo (Unidad con Cliente)
    Arrived --> Completed: 4. Servicio Cerrado (Liberación de Proveedor)
    Assigned --> Cancelled: Servicio Cancelado
    EnRoute --> Cancelled: Servicio Cancelado
    Arrived --> Cancelled: Servicio Cancelado
    Completed --> [*]
    Cancelled --> [*]
```

---

## 🧮 3. Algoritmo de Optimización Multi-criterio

$$\text{Score} = (\omega_d \cdot \text{Score}_{\text{distancia}}) + (\omega_c \cdot \text{Score}_{\text{costo}}) + (\omega_r \cdot \text{Score}_{\text{calificación}}) + (\omega_k \cdot \text{Score}_{\text{capacidad}})$$

- **Distancia GPS ($\omega_d = 40\%$):** Cercanía al cliente.
- **Costo por Km ($\omega_c = 30\%$):** Tarifa económica.
- **Calificación ($\omega_r = 20\%$):** Rating (1 a 5 estrellas).
- **Capacidad ($\omega_k = 10\%$):** Carga de trabajo simultánea.

---

## 🗺️ 4. Roadmap Técnico

- **Fase 1 (Completada ✅):** Clean Architecture, CRUD Proveedores, Algoritmo de Optimización y UI React 18.
- **Fase 2 (En Progreso 🚀):** Notificaciones en tiempo real vía WebSockets (SignalR) y Webhooks Twilio.
- **Fase 3 (Futuro 🔮):** Matriz de rutas con tráfico en vivo (Google Maps / OpenStreetMap) y despliegue Kubernetes.
