# ⚖️ Decisiones Técnicas y Estándares - AsisYa

Documento que recopila las decisiones de diseño arquitectónico (ADRs), análisis de refactorización y convenciones del squad.

---

## 🏛️ 1. Registro de Decisiones de Arquitectura (ADRs)

1. **ADR-001: Adopción de .NET 8 y Clean Architecture:**  
   Garantiza separación clara entre el núcleo de dominio, casos de uso (MediatR CQRS) e infraestructura (EF Core / Npgsql).
2. **ADR-002: Persistencia Relacional PostgreSQL + PostGIS:**  
   Permite realizar consultas geoespaciales nativas de alta velocidad para medir distancias cliente-proveedor.
3. **ADR-003: EF Core 8 Atomic Bulk Update (`ExecuteUpdateAsync`):**  
   Previene excepciones de concurrencia al actualizar estados de asistencia directamente en PostgreSQL sin bloqueos de memoria.

---

## 📜 2. Estándares de Código y Git

- **Convenciones .NET:** PascalCase para clases y métodos, camelCase para parámetros.
- **Convenciones React:** TypeScript estricto, Hooks reutilizables (`useCases`, `useAuth`), componentes funcionales.
- **Git Branching:** `main` (Producción), `develop` (Integración), `feature/*` (Nuevas características).
