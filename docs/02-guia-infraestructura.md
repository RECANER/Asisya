# 🛠️ Guía de Infraestructura y Despliegue - AsisYa

Documento para despliegue y mantenimiento con **Docker Compose**, **PostgreSQL 16 (PostGIS)** y **Redis**.

---

## 🐳 1. Orquestación con Docker Compose

```mermaid
graph LR
    Client([💻 Navegador Web]) -->|Puerto 3000| Frontend[asisya-frontend - Nginx]
    Frontend -->|Puerto 5000| Backend[asisya-provider-optimizer-api - .NET 8]
    Backend -->|Puerto 5432| DB[(asisya-postgres - PostGIS)]
    Backend -->|Puerto 6379| Redis[(asisya-redis)]
```

### Ejecución Rápida:
```bash
docker-compose up --build -d
```

### Puertos Expuestos:
- **Frontend Web (React 18):** `http://localhost:3000`
- **Backend API (Swagger):** `http://localhost:5000/swagger`
- **PostgreSQL:** `localhost:5432` (`User: postgres`, `Pass: Admin123`, `Db: asisya_providers_db`)
- **Redis:** `localhost:6379`

---

## 🐘 2. Base de Datos PostgreSQL + PostGIS

Al arrancar la API .NET 8, `Program.cs` inicializa automáticamente el esquema relacional en PostgreSQL:
- `providers`: Tabla de catálogo de proveedores con coordenadas GPS.
- `assistance_cases`: Tabla de casos con ciclo de vida.
- `case_status_logs`: Histórico de auditoría.

---

## 🔧 3. Solución de Problemas (Troubleshooting)

### A. Liberar DLLs Bloqueados en Windows:
```powershell
taskkill /F /IM ProviderOptimizer.Api.exe /T
```

### B. Reiniciar Infraestructura desde Cero:
```bash
docker-compose down -v
docker-compose up -d
```
