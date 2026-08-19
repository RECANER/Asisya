-- =============================================================================
-- ASISYA - SCRIPT DE MÓDULO DE CASOS DE ASISTENCIA Y SEGUIMIENTO EN TIEMPO REAL
-- Base de Datos: asisya_providers_db
-- Módulo: Registro, Notificación y Seguimiento de Casos de Asistencia
-- =============================================================================

-- 1. Crear Tabla de Casos de Asistencia (assistance_cases)
CREATE TABLE IF NOT EXISTS assistance_cases (
    "Id" UUID NOT NULL,
    "CaseNumber" VARCHAR(50) NOT NULL,
    "AssistanceRequestId" VARCHAR(100) NOT NULL,
    "ProviderId" UUID NOT NULL,
    "ServiceType" VARCHAR(50) NOT NULL,
    "ClientLatitude" DOUBLE PRECISION NOT NULL,
    "ClientLongitude" DOUBLE PRECISION NOT NULL,
    "DistanceKm" DOUBLE PRECISION NOT NULL,
    "EstimatedEtaMinutes" INT NOT NULL,
    "Status" VARCHAR(50) NOT NULL DEFAULT 'Assigned',
    "NotificationSent" BOOLEAN NOT NULL DEFAULT TRUE,
    "NotificationSentAt" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP WITH TIME ZONE NULL,
    "CompletedAt" TIMESTAMP WITH TIME ZONE NULL,
    CONSTRAINT "PK_assistance_cases" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_assistance_cases_providers" FOREIGN KEY ("ProviderId") REFERENCES providers("Id") ON DELETE CASCADE
);

-- 2. Crear Tabla de Historial de Estados (case_status_logs)
CREATE TABLE IF NOT EXISTS case_status_logs (
    "Id" UUID NOT NULL,
    "CaseId" UUID NOT NULL,
    "Status" VARCHAR(50) NOT NULL,
    "Notes" VARCHAR(255) NULL,
    "Timestamp" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT "PK_case_status_logs" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_case_status_logs_assistance_cases" FOREIGN KEY ("CaseId") REFERENCES assistance_cases("Id") ON DELETE CASCADE
);

-- 3. Crear Índices de Optimización para Casos
CREATE INDEX IF NOT EXISTS "IX_assistance_cases_Status" ON assistance_cases ("Status");
CREATE INDEX IF NOT EXISTS "IX_assistance_cases_ProviderId" ON assistance_cases ("ProviderId");
CREATE INDEX IF NOT EXISTS "IX_case_status_logs_CaseId" ON case_status_logs ("CaseId");
