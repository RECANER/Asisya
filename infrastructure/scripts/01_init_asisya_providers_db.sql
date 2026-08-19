-- =============================================================================
-- ASISYA - SCRIPT DE INICIALIZACIÓN DE BASE DE DATOS POSTGRESQL + POSTGIS
-- Base de Datos: asisya_providers_db
-- Módulo: Asignación Inteligente de Proveedores (ProviderOptimizerService)
-- =============================================================================

-- 1. Habilitar extensión espacial PostGIS
CREATE EXTENSION IF NOT EXISTS postgis;

-- 2. Crear Tabla de Proveedores (providers)
-- Nota: "xmin" es una columna de sistema implícita de PostgreSQL utilizada por EF Core para control de concurrencia optimista.
CREATE TABLE IF NOT EXISTS providers (
    "Id" UUID NOT NULL,
    "Name" VARCHAR(150) NOT NULL,
    "Phone" VARCHAR(50) NULL,
    "ServiceType" VARCHAR(50) NOT NULL,
    "Latitude" DOUBLE PRECISION NOT NULL,
    "Longitude" DOUBLE PRECISION NOT NULL,
    "IsAvailable" BOOLEAN NOT NULL DEFAULT TRUE,
    "Rating" DOUBLE PRECISION NOT NULL DEFAULT 5.0,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "LastAssignedAt" TIMESTAMP WITH TIME ZONE NULL,
    CONSTRAINT "PK_providers" PRIMARY KEY ("Id")
);

-- 3. Crear Índices de Optimización Geoespacial y Filtros
CREATE INDEX IF NOT EXISTS "IX_providers_ServiceType_IsAvailable" 
ON providers ("ServiceType", "IsAvailable");

-- 4. Sembrado de Datos Iniciales (Proveedores simulados en Bogotá)
INSERT INTO providers ("Id", "Name", "Phone", "ServiceType", "Latitude", "Longitude", "IsAvailable", "Rating", "CreatedAt")
VALUES
    -- Grúas (TowTruck)
    ('11111111-1111-1111-1111-111111111111', 'Grúas Express Norte', '+573001234567', 'TowTruck', 4.7110, -74.0721, TRUE, 4.8, CURRENT_TIMESTAMP),
    ('22222222-2222-2222-2222-222222222222', 'Asistencia Vial Chapinero', '+573002345678', 'TowTruck', 4.6533, -74.0628, TRUE, 4.5, CURRENT_TIMESTAMP),
    ('33333333-3333-3333-3333-333333333333', 'Grúas Rápido Teusaquillo', '+573003456789', 'TowTruck', 4.6300, -74.0800, TRUE, 4.9, CURRENT_TIMESTAMP),
    ('44444444-4444-4444-4444-444444444444', 'Grúas del Sur Kennedy', '+573004567890', 'TowTruck', 4.6250, -74.1500, TRUE, 4.2, CURRENT_TIMESTAMP),

    -- Cerrajería Vehicular (Locksmith)
    ('55555555-5555-5555-5555-555555555555', 'Cerrajería Móvil 24/7 Zona Rosa', '+573005678901', 'Locksmith', 4.6660, -74.0550, TRUE, 4.7, CURRENT_TIMESTAMP),
    ('66666666-6666-6666-6666-666666666666', 'Llaves y Auxilio Suba', '+573006789012', 'Locksmith', 4.7400, -74.0850, TRUE, 4.6, CURRENT_TIMESTAMP),

    -- Auxilio de Batería (BatteryAux)
    ('77777777-7777-7777-7777-777777777777', 'Baterías Ya! Usaquén', '+573007890123', 'BatteryAux', 4.6980, -74.0300, TRUE, 4.9, CURRENT_TIMESTAMP),
    ('88888888-8888-8888-8888-888888888888', 'Auxilio Eléctrico Fontibón', '+573008901234', 'BatteryAux', 4.6700, -74.1400, TRUE, 4.4, CURRENT_TIMESTAMP)
ON CONFLICT ("Id") DO NOTHING;
