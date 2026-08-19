# 🚗 ASISYA — Sistema de Asistencias Vehiculares
## Módulo: Asignación Inteligente de Proveedores (ProviderOptimizerService)

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![React](https://img.shields.io/badge/React-18.3-61DAFB?logo=react)
![TypeScript](https://img.shields.io/badge/TypeScript-5.3-3178C6?logo=typescript)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?logo=postgresql)
![Redis](https://img.shields.io/badge/Redis-7.2-DC382D?logo=redis)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?logo=docker)

---

## 🚀 VISIÓN DEL PROYECTO

El **Sistema de Asistencias Vehiculares de ASISYA** es una plataforma de alta disponibilidad y tiempo real diseñada para orquestar la atención de emergencias en carretera (grúas, cerrajería vehicular, auxilio de batería, mecánica).

Este repositorio contiene la **implementación ejecutable del microservicio `ProviderOptimizerService`**, responsable de la selección y reserva del proveedor óptimo mediante una función multi-criterio de idoneidad (ETA, Distancia, Disponibilidad y Rating), con sincronización en tiempo real y persistencia en PostgreSQL.

---

## 📚 DOCUMENTACIÓN DEL PROYECTO

Toda la documentación técnica se encuentra organizada y estructurada en el directorio [`docs/`](docs/):

| Guía | Ubicación | Descripción |
| :--- | :--- | :--- |
| **Arquitectura & Roadmap** | 🏗️ [`docs/01-arquitectura-y-roadmap.md`](docs/01-arquitectura-y-roadmap.md) | Clean Architecture, CQRS, Fórmula de Optimización y Máquina de Estados. |
| **Infraestructura & Despliegue** | 🛠️ [`docs/02-guia-infraestructura.md`](docs/02-guia-infraestructura.md) | Despliegue Docker Compose, PostgreSQL 16 (PostGIS), Redis y Troubleshooting. |
| **Manual de Usuario y React** | 👥 [`docs/03-guia-usuario-y-react.md`](docs/03-guia-usuario-y-react.md) | Manual de la Web App (CRUD Proveedores, Simulador de ETA, Seguimiento en Tiempo Real). |
| **Especificación de API REST** | 🔌 [`docs/04-guia-api-rest.md`](docs/04-guia-api-rest.md) | Documentación de endpoints REST, JWT Auth, Swagger y payloads JSON. |
| **Decisiones & Estándares** | ⚖️ [`docs/05-decisiones-y-estandares.md`](docs/05-decisiones-y-estandares.md) | ADRs de arquitectura, análisis de refactorización y estándares Git. |

---

## ⚡ EJECUCIÓN RÁPIDA CON DOCKER COMPOSE

```bash
# 1. Clonar el repositorio
git clone https://github.com/tu-usuario/asisya-provider-optimizer.git
cd asisya-provider-optimizer

# 2. Levantar la infraestructura y microservicios
docker-compose up --build -d
```

### Puertos Expuestos:
- **Web App (React Dashboard):** [http://localhost:3000](http://localhost:3000)
- **API Swagger / OpenApi:** [http://localhost:5000/swagger](http://localhost:5000/swagger)
- **PostgreSQL:** `localhost:5432` (`User: postgres`, `Pass: Admin123`, `Db: asisya_providers_db`)
- **Redis:** `localhost:6379`
