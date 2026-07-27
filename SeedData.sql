-- ============================================================
-- TechAir - Script de datos de prueba
-- Ejecutar después de aplicar todas las migraciones
-- ============================================================

USE TechAirDB;
GO

-- Limpiar tablas en orden inverso de dependencias
DELETE FROM ChecklistRecords;
DELETE FROM WorkOrderSpareParts;
DELETE FROM WorkOrderTechnicians;
DELETE FROM PhotoRecords;
DELETE FROM WorkOrders;
DELETE FROM MaintenancePlans;
DELETE FROM ChecklistItems;
DELETE FROM Checklists;
DELETE FROM Assets;
DELETE FROM SpareParts;
DELETE FROM Technicians;
DELETE FROM Clients;
DELETE FROM AssetTypes;
DELETE FROM Zones;
DELETE FROM Cities;
DELETE FROM States;
DELETE FROM Countries;
GO

-- Identity seeds reset is removed because fresh EF databases start at 1 automatically.
GO

-- ══════════════════════════════════════════════════════════════
-- 1. ZONAS GEOGRÁFICAS
-- ══════════════════════════════════════════════════════════════

INSERT INTO Countries (Name) VALUES
('República Dominicana'),   -- 1
('Puerto Rico');            -- 2

INSERT INTO States (Name, CountryId) VALUES
('Distrito Nacional', 1),   -- 1
('Santo Domingo', 1),       -- 2
('Santiago', 1),            -- 3
('San Juan', 2);            -- 4

INSERT INTO Cities (Name, StateId) VALUES
('Santo Domingo', 1),       -- 1
('Santo Domingo Este', 2),  -- 2
('Santo Domingo Norte', 2), -- 3
('Santiago de los Caballeros', 3), -- 4
('San Juan', 4);            -- 5

INSERT INTO Zones (Name, CityId) VALUES
('Piantini', 1),            -- 1
('Naco', 1),                -- 2
('Bella Vista', 1),         -- 3
('Los Mina', 2),            -- 4
('Villa Mella', 3),         -- 5
('Centro Histórico', 4),    -- 6
('Condado', 5);             -- 7

-- ══════════════════════════════════════════════════════════════
-- 2. TIPOS DE EQUIPO
-- ══════════════════════════════════════════════════════════════

INSERT INTO AssetTypes (Name) VALUES
('Split Inverter'),         -- 1
('Split Convencional'),     -- 2
('Cassette'),               -- 3
('Mini Split'),             -- 4
('Piso Techo'),             -- 5
('Chiller');                -- 6

-- ══════════════════════════════════════════════════════════════
-- 3. CLIENTES
-- ══════════════════════════════════════════════════════════════

INSERT INTO Clients (Name, Email, Phone, BillingAddress, IsActive) VALUES
('Hospital General Plaza de la Salud', 'mantenimiento@hgps.com.do', '809-565-7477', 'Av. Ortega y Gasset, Piantini', 1),
('Hotel Barceló Santo Domingo', 'facilidades@barcelo.com', '809-563-5000', 'Av. Máximo Gómez esq. 27 de Febrero', 1),
('Centro Comercial Ágora Mall', 'operaciones@agoramall.com.do', '809-381-1333', 'Av. Abraham Lincoln esq. John F. Kennedy', 1),
('Supermercados Nacional', 'servicios@nacional.com.do', '809-333-6262', 'Av. Lope de Vega #4, Naco', 1),
('Grupo Ramos', 'infraestructura@gruporamos.com', '809-472-0303', 'Av. Duarte Km 10, Santo Domingo Norte', 1),
('Universidad INTEC', 'planta.fisica@intec.edu.do', '809-567-9271', 'Av. Los Próceres, Los Jardines del Norte', 1),
('Cliente Inactivo Test', 'inactivo@test.com', '809-000-0000', 'N/A', 0);

-- ══════════════════════════════════════════════════════════════
-- 4. TÉCNICOS
-- ══════════════════════════════════════════════════════════════

-- TechnicianLevel: Junior=1, Mid=2, Senior=3, Master=4
-- TechnicianStatus: Busy=0 (string 'Busy'), Available=1 (string 'Available')

INSERT INTO Technicians (Name, Email, Phone, TechnicianIsActive, Level, ZoneId, Status) VALUES
('Carlos Méndez', 'carlos.mendez@techair.com', '809-555-0101', 1, 4, 1, 'Available'),    -- Master, Piantini
('María Santos', 'maria.santos@techair.com', '809-555-0102', 1, 3, 2, 'Available'),       -- Senior, Naco
('José Ramírez', 'jose.ramirez@techair.com', '809-555-0103', 1, 3, 3, 'Busy'),            -- Senior, Bella Vista
('Ana Lucía Pérez', 'ana.perez@techair.com', '809-555-0104', 1, 2, 4, 'Available'),       -- Mid, Los Mina
('Pedro Martínez', 'pedro.martinez@techair.com', '809-555-0105', 1, 2, 5, 'Available'),   -- Mid, Villa Mella
('Luis Hernández', 'luis.hernandez@techair.com', '809-555-0106', 1, 1, 6, 'Available'),   -- Junior, Santiago
('Rosa Díaz', 'rosa.diaz@techair.com', '809-555-0107', 1, 1, 7, 'Available'),             -- Junior, Condado
('Técnico Inactivo', 'inactivo@techair.com', '809-555-0000', 0, 1, 1, 'Available');       -- Inactivo

-- ══════════════════════════════════════════════════════════════
-- 5. REPUESTOS
-- ══════════════════════════════════════════════════════════════

INSERT INTO SpareParts (Name, AvailableQuantity, MinimumQuantity, UnitCost, IsSparePartActive) VALUES
('Filtro de aire estándar', 50, 10, 350.00, 1),
('Gas refrigerante R-410A (libra)', 30, 8, 1200.00, 1),
('Compresor rotativo 12000 BTU', 5, 2, 18500.00, 1),
('Tarjeta electrónica inverter', 8, 3, 7800.00, 1),
('Motor de ventilador indoor', 12, 4, 4500.00, 1),
('Capacitor de arranque 35μF', 25, 10, 650.00, 1),
('Termostato digital programable', 15, 5, 2800.00, 1),
('Tubería de cobre 1/4" (metro)', 40, 15, 280.00, 1),
('Válvula de expansión', 6, 2, 5200.00, 1),
('Sensor de temperatura', 20, 8, 950.00, 1),
('Repuesto descontinuado', 0, 0, 0.00, 0);

-- ══════════════════════════════════════════════════════════════
-- 6. EQUIPOS (ASSETS)
-- ══════════════════════════════════════════════════════════════

-- CapacityUnit: BTU=1, HP=2, Kw=3, kWh=4, Other=5 (stored as string)

INSERT INTO Assets (Serial, Brand, Model, CapacityValue, CapacityUnit, ExactAddress, ReferencePoint, IsAssetActive, ZoneId, ClientId, AssetTypeId) VALUES
-- Hospital (Cliente 1) - 3 equipos
('INV-2024-001', 'Daikin', 'FTXS60LVMA', 24000, 'BTU', 'Piso 3, Sala de Espera', 'Al lado del ascensor principal', 1, 1, 1, 1),
('INV-2024-002', 'Daikin', 'FTXS35LVMA', 12000, 'BTU', 'Piso 2, Oficina Administrativa', 'Frente a recepción', 1, 1, 1, 1),
('CAS-2023-001', 'Carrier', '40MBCQ48', 48000, 'BTU', 'Piso 1, Lobby Principal', 'Entrada principal', 1, 1, 1, 3),

-- Hotel Barceló (Cliente 2) - 3 equipos
('SPL-2024-010', 'Samsung', 'AR24TVHQAWKNAP', 24000, 'BTU', 'Habitación 501', 'Ala norte, piso 5', 1, 3, 2, 2),
('SPL-2024-011', 'Samsung', 'AR12TVHQAWKNAP', 12000, 'BTU', 'Salón de Conferencias A', 'Planta baja', 1, 3, 2, 2),
('CHI-2022-001', 'Trane', 'RTAC200', 60, 'HP', 'Azotea', 'Torre principal', 1, 3, 2, 6),

-- Ágora Mall (Cliente 3) - 2 equipos
('PIS-2023-005', 'LG', 'ABNQ48GM3A4', 48000, 'BTU', 'Nivel 2, Pasillo Central', 'Cerca de food court', 1, 2, 3, 5),
('CAS-2024-003', 'Carrier', '40MBCQ36', 36000, 'BTU', 'Nivel 1, Tienda Ancla', 'Entrada Av. Lincoln', 1, 2, 3, 3),

-- Nacional (Cliente 4) - 2 equipos
('MIN-2024-020', 'Midea', 'MSAGIC-18NF', 18000, 'BTU', 'Área de Cajas', 'Sucursal Naco', 1, 2, 4, 4),
('MIN-2024-021', 'Midea', 'MSAGIC-24NF', 24000, 'BTU', 'Oficina Gerencia', 'Sucursal Naco, 2do piso', 1, 2, 4, 4),

-- Grupo Ramos (Cliente 5) - 1 equipo
('SPL-2023-030', 'LG', 'S4NQ12JA3QG', 12000, 'BTU', 'Oficina Principal', 'Edificio corporativo', 1, 5, 5, 1),

-- INTEC (Cliente 6) - 1 equipo
('INV-2023-040', 'Daikin', 'FTKC71TVMA', 24000, 'BTU', 'Aula Magna', 'Edificio A, planta baja', 1, 5, 6, 1),

-- Equipo inactivo
('OLD-2018-001', 'Carrier', 'OBSOLETO', 12000, 'BTU', 'Almacén', 'N/A', 0, 1, 1, 2);

-- ══════════════════════════════════════════════════════════════
-- 7. CHECKLISTS
-- ══════════════════════════════════════════════════════════════

INSERT INTO Checklists (Name, AssetTypeId, IsDeleted) VALUES
('Mantenimiento Preventivo - Split Inverter', 1, 0),    -- 1
('Mantenimiento Preventivo - Split Convencional', 2, 0), -- 2
('Inspección - Cassette', 3, 0),                         -- 3
('Mantenimiento Preventivo - Chiller', 6, 0),            -- 4
('Checklist Eliminado Test', 1, 1);                      -- 5 (soft deleted)

INSERT INTO ChecklistItems (ChecklistId, TaskDescription) VALUES
-- Checklist 1: Split Inverter
(1, 'Verificar temperatura de entrada y salida del evaporador'),
(1, 'Limpiar filtros de aire'),
(1, 'Verificar presión de gas refrigerante'),
(1, 'Inspeccionar conexiones eléctricas'),
(1, 'Limpiar serpentín del condensador'),
(1, 'Verificar amperaje del compresor'),
(1, 'Revisar drenaje de condensado'),
(1, 'Verificar funcionamiento del control remoto'),

-- Checklist 2: Split Convencional
(2, 'Limpiar filtros de aire'),
(2, 'Verificar nivel de gas refrigerante'),
(2, 'Inspeccionar capacitor de arranque'),
(2, 'Limpiar serpentín del evaporador'),
(2, 'Verificar voltaje de alimentación'),
(2, 'Revisar estado de la tubería de cobre'),

-- Checklist 3: Cassette
(3, 'Inspeccionar panel decorativo'),
(3, 'Limpiar las 4 salidas de aire'),
(3, 'Verificar bomba de condensado'),
(3, 'Revisar anclaje al techo'),
(3, 'Verificar funcionamiento del termostato'),

-- Checklist 4: Chiller
(4, 'Verificar presión de aceite del compresor'),
(4, 'Inspeccionar intercambiador de calor'),
(4, 'Revisar sistema de control BMS'),
(4, 'Verificar torre de enfriamiento'),
(4, 'Inspeccionar válvulas de servicio');

-- ══════════════════════════════════════════════════════════════
-- 8. PLANES DE MANTENIMIENTO
-- ══════════════════════════════════════════════════════════════

INSERT INTO MaintenancePlans (MaintenancePlanName, FrequencyInDays, LastMaintenanceDate, NextMaintenanceDate, IsPlanActive, AssetId, ComplexityLevel) VALUES
('Preventivo Trimestral - Daikin Sala Espera',  90, '2026-05-15', '2026-08-13', 1, 1, 2),
('Preventivo Mensual - Lobby Hospital',         30, '2026-07-01', '2026-07-31', 1, 3, 3),
('Preventivo Semestral - Chiller Barceló',     180, '2026-01-20', '2026-07-19', 1, 6, 4),
('Preventivo Trimestral - Ágora Mall Pasillo',  90, '2026-06-01', '2026-08-30', 1, 7, 2),
('Preventivo Mensual - Nacional Cajas',         30, '2026-07-10', '2026-08-09', 1, 9, 1),
('Plan Inactivo Test',                          30,  NULL,         NULL,         0, 11, 1);

-- ══════════════════════════════════════════════════════════════
-- 9. ÓRDENES DE TRABAJO
-- ══════════════════════════════════════════════════════════════

-- WorkOrderStatus: Pending=1, InProgress=2, PendingSparePart=3, Completed=4, Invoiced=5, Cancelled=6
-- WorkOrderPriority: Low=1, Medium=2, High=3
-- WorkOrderType: PreventiveMaintenance=1, Repair=2, Installation=3

INSERT INTO WorkOrders (Description, Type, Priority, Status, CreationDate, CompletionDate, ComplexityLevel, MaintenancePlanId, ClientId, AssetId) VALUES
-- Pendiente
('Mantenimiento preventivo trimestral del split inverter en sala de espera, piso 3',
 'PreventiveMaintenance', 'Medium', 'Pending', '2026-07-20', NULL, 2, 1, 1, 1),

-- En progreso
('Reparación de fuga de gas refrigerante en cassette del lobby principal',
 'Repair', 'High', 'InProgress', '2026-07-18', NULL, 3, NULL, 1, 3),

-- Esperando repuesto
('Reemplazo de tarjeta electrónica inverter dañada por fluctuación eléctrica',
 'Repair', 'High', 'PendingSparePart', '2026-07-15', NULL, 3, NULL, 2, 4),

-- Completada
('Mantenimiento preventivo semestral del chiller - inspección completa',
 'PreventiveMaintenance', 'Medium', 'Completed', '2026-07-10', '2026-07-12', 4, 3, 2, 6),

-- Facturada
('Instalación de split inverter nuevo en oficina administrativa',
 'Installation', 'Low', 'Invoiced', '2026-06-25', '2026-06-28', 2, NULL, 1, 2),

-- Cancelada
('Reparación cancelada por reemplazo total del equipo',
 'Repair', 'Medium', 'Cancelled', '2026-07-01', NULL, 2, NULL, 5, 11),

-- Más órdenes activas para variedad
('Limpieza profunda de serpentines en food court',
 'PreventiveMaintenance', 'Medium', 'Pending', '2026-07-22', NULL, 2, 4, 3, 7),

('Reparación de motor de ventilador indoor - ruido excesivo',
 'Repair', 'High', 'InProgress', '2026-07-21', NULL, 2, NULL, 4, 9),

('Instalación de termostato digital programable',
 'Installation', 'Low', 'Pending', '2026-07-23', NULL, 1, NULL, 6, 12);

-- ══════════════════════════════════════════════════════════════
-- 10. ASIGNACIÓN DE TÉCNICOS A ÓRDENES
-- ══════════════════════════════════════════════════════════════

INSERT INTO WorkOrderTechnicians (TechnicianId, WorkOrderId, HoursWorked, AssignmentDate, IsLeadTechnician) VALUES
-- Orden 1 (Pending): Carlos líder
(1, 1, 0, '2026-07-20', 1),

-- Orden 2 (InProgress): José líder + Ana apoyo
(3, 2, 4, '2026-07-18', 1),
(4, 2, 3, '2026-07-18', 0),

-- Orden 3 (PendingSparePart): María
(2, 3, 2, '2026-07-15', 1),

-- Orden 4 (Completed): Carlos líder + Pedro apoyo
(1, 4, 16, '2026-07-10', 1),
(5, 4, 12, '2026-07-10', 0),

-- Orden 5 (Invoiced): María líder + Luis apoyo
(2, 5, 8, '2026-06-25', 1),
(6, 5, 6, '2026-06-25', 0),

-- Orden 7 (Pending): Pedro
(5, 7, 0, '2026-07-22', 1),

-- Orden 8 (InProgress): Ana
(4, 8, 2, '2026-07-21', 1),

-- Orden 9 (Pending): Rosa
(7, 9, 0, '2026-07-23', 1);

-- ══════════════════════════════════════════════════════════════
-- 11. REPUESTOS USADOS EN ÓRDENES
-- ══════════════════════════════════════════════════════════════

INSERT INTO WorkOrderSpareParts (SparePartId, WorkOrderId, QuantityUsed, UnitCost) VALUES
-- Orden 2: fuga de gas → gas refrigerante + válvula
(2, 2, 3, 1200.00),
(9, 2, 1, 5200.00),

-- Orden 3: esperando tarjeta electrónica
(4, 3, 1, 7800.00),

-- Orden 4: mantenimiento chiller → filtros + sensor
(1, 4, 4, 350.00),
(10, 4, 2, 950.00),

-- Orden 5: instalación → tubería + filtro
(8, 5, 6, 280.00),
(1, 5, 2, 350.00),

-- Orden 8: motor de ventilador
(5, 8, 1, 4500.00);

-- ══════════════════════════════════════════════════════════════
-- 12. REGISTROS DE CHECKLIST EN ÓRDENES
-- ══════════════════════════════════════════════════════════════

-- ItemStatus: NotCompleted=1, Completed=2 (stored as string)
-- Usando ChecklistItems del checklist 1 (IDs 1-8) para la orden 4 (completada)

INSERT INTO ChecklistRecords (WorkOrderId, ChecklistItemId, Status, Notes) VALUES
(4, 1, 'Completed', 'Temperatura entrada: 24°C, salida: 12°C - Normal'),
(4, 2, 'Completed', 'Filtros lavados y secados'),
(4, 3, 'Completed', 'Presión R-410A: 120 PSI lado bajo - Normal'),
(4, 4, 'Completed', 'Conexiones firmes, sin recalentamiento'),
(4, 5, 'Completed', 'Serpentín limpio con hidrolavadora'),
(4, 6, 'Completed', 'Amperaje: 5.2A - Dentro del rango'),
(4, 7, 'Completed', 'Drenaje limpio y funcionando'),
(4, 8, 'Completed', 'Control remoto OK, pilas nuevas'),

-- Orden 2 (InProgress) - checklist parcialmente completado (Cassette, IDs 15-19)
(2, 15, 'Completed', 'Panel decorativo en buen estado'),
(2, 16, 'Completed', 'Salidas de aire limpias'),
(2, 17, 'NotCompleted', 'Pendiente - bomba hace ruido intermitente'),
(2, 18, 'Completed', 'Anclaje firme'),
(2, 19, 'NotCompleted', 'Pendiente verificar después de reparar fuga');

-- ══════════════════════════════════════════════════════════════
-- 13. FOTOS
-- ══════════════════════════════════════════════════════════════

-- PhotoType: Before=1, After=2 (stored as string)

INSERT INTO PhotoRecords (WorkOrderId, Description, FilePath, UploadDate, Type) VALUES
-- Orden 2 (reparación en progreso)
(2, 'Fuga visible en conexión de tubería del condensador', '/photos/wo-2/before_fuga_tuberia.jpg', '2026-07-18 09:15:00', 'Before'),
(2, 'Detalle de la corrosión en la válvula', '/photos/wo-2/before_corrosion_valvula.jpg', '2026-07-18 09:20:00', 'Before'),

-- Orden 4 (completada)
(4, 'Estado del serpentín antes de limpieza', '/photos/wo-4/before_serpentin.jpg', '2026-07-10 08:30:00', 'Before'),
(4, 'Serpentín después de hidrolavado', '/photos/wo-4/after_serpentin.jpg', '2026-07-12 14:00:00', 'After'),
(4, 'Filtros limpios instalados', '/photos/wo-4/after_filtros.jpg', '2026-07-12 14:15:00', 'After'),

-- Orden 5 (facturada - instalación)
(5, 'Ubicación antes de instalar', '/photos/wo-5/before_ubicacion.jpg', '2026-06-25 10:00:00', 'Before'),
(5, 'Equipo instalado y funcionando', '/photos/wo-5/after_instalacion.jpg', '2026-06-28 16:00:00', 'After'),
(5, 'Prueba de temperatura final: 18°C', '/photos/wo-5/after_temperatura.jpg', '2026-06-28 16:30:00', 'After'),

-- Orden 8 (en progreso)
(8, 'Motor de ventilador con desgaste visible', '/photos/wo-8/before_motor.jpg', '2026-07-21 11:00:00', 'Before');

PRINT '✅ Datos de prueba insertados correctamente';
PRINT '';
PRINT 'Resumen:';
PRINT '  • 2 países, 4 estados, 5 ciudades, 7 zonas';
PRINT '  • 6 tipos de equipo';
PRINT '  • 7 clientes (6 activos + 1 inactivo)';
PRINT '  • 8 técnicos (7 activos + 1 inactivo)';
PRINT '  • 11 repuestos (10 activos + 1 inactivo)';
PRINT '  • 13 equipos (12 activos + 1 inactivo)';
PRINT '  • 5 checklists (4 activos + 1 eliminado) con 24 items';
PRINT '  • 6 planes de mantenimiento (5 activos + 1 inactivo)';
PRINT '  • 9 órdenes de trabajo (todos los estados)';
PRINT '  • 11 asignaciones técnico-orden';
PRINT '  • 8 repuestos usados en órdenes';
PRINT '  • 13 registros de checklist';
PRINT '  • 9 fotos (before/after)';
GO
