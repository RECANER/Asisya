# 🔌 Guía de Uso de la API REST - AsisYa

Especificación de los endpoints HTTP expuestos por la API en **.NET 8** (`http://localhost:5000/api/v1`).

---

## 📄 1. OpenAPI / Swagger

Acceso interactivo:
👉 `http://localhost:5000/swagger`

---

## 🔑 2. Resumen de Endpoints

| Método | Endpoint | Descripción |
| :--- | :--- | :--- |
| `POST` | `/api/v1/Auth/login` | Genera Token JWT de sesión |
| `GET` | `/api/v1/Providers` | Obtiene lista de proveedores |
| `POST` | `/api/v1/Providers` | Registra un nuevo proveedor |
| `PUT` | `/api/v1/Providers/{id}` | Actualiza datos del proveedor |
| `POST` | `/api/v1/ProviderOptimizer/optimize` | Calcula proveedor óptimo y crea caso en PostgreSQL |
| `GET` | `/api/v1/AssistanceCases` | Obtiene historial de casos |
| `PUT` | `/api/v1/AssistanceCases/{id}/status` | Avanza el estado del caso en PostgreSQL |

---

## 💻 3. Ejemplo de Solicitud de Optimización

```json
POST /api/v1/ProviderOptimizer/optimize
{
  "assistanceRequestId": "REQ-2026-0819",
  "serviceType": "Locksmith",
  "clientLatitude": 4.6500,
  "clientLongitude": -74.0500,
  "maxDistanceKm": 25.0,
  "weightDistance": 0.4,
  "weightCost": 0.3,
  "weightRating": 0.2,
  "weightCapacity": 0.1
}
```
