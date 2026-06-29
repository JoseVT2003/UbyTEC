-- ============================================================================
-- UBYTEC DATABASE - MASTER INSTALLATION SCRIPT
-- ============================================================================
-- Este script contiene todos los procedimientos almacenados, triggers y vistas
-- necesarios para la operación completa del sistema UbyTec
--
-- EJECUCIÓN:
-- 1. Crear la base de datos primero: CREATE DATABASE ubybase;
-- 2. Executar este script en la base de datos ubybase
-- 3. Ejecutar poblacion-tablas-uby.sql para datos iniciales
--
-- CONTENIDO:
-- - Stored Procedures (3 obligatorios + extras)
-- - Triggers (2+)
-- - Vistas (3+)
-- - Auditoría y control
-- ============================================================================

-- ============================================================================
-- VERIFICAR QUE LA BASE DE DATOS EXISTE
-- ============================================================================
IF DB_ID('ubybase') IS NULL
BEGIN
    PRINT 'ERROR: Base de datos ubybase no existe. Créala primero.'
    RETURN
END

USE [ubybase];

-- ============================================================================
-- CREAR TABLAS DE AUDITORÍA (si no existen)
-- ============================================================================

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AuditoriaCambiosEstadoPedido]') AND type in (N'U'))
BEGIN
    CREATE TABLE AuditoriaCambiosEstadoPedido (
        id_auditoria INT PRIMARY KEY IDENTITY(1,1),
        num_pedido INT NOT NULL,
        estado_anterior NVARCHAR(50),
        estado_nuevo NVARCHAR(50) NOT NULL,
        fecha_cambio DATETIME DEFAULT GETDATE(),
        usuario_cambio NVARCHAR(128) DEFAULT SUSER_SNAME(),
        FOREIGN KEY (num_pedido) REFERENCES Pedido(num_pedido)
    );
    PRINT 'Tabla AuditoriaCambiosEstadoPedido creada.'
END
ELSE
    PRINT 'Tabla AuditoriaCambiosEstadoPedido ya existe.'

-- ============================================================================
-- CREAR VIEWS
-- ============================================================================

-- Vista 1: Reporte Consolidado de Ventas
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[vista_reporte_consolidacion]') AND type = 'V')
BEGIN
    EXEC('CREATE VIEW [dbo].[vista_reporte_consolidacion] AS
    SELECT 
        c.nombre AS NombreCliente,
        ca.nombre AS NombreComercio,
        r.nombre + ' + CHAR(32) + '+ r.apellido1 AS NombreRepartidor,
        COUNT(p.num_pedido) AS TotalCompras,
        SUM(p.monto_total) AS MontoTotal
    FROM Cliente c
    INNER JOIN PedidosCliente pc ON c.cedula = pc.cedula_cliente
    INNER JOIN Pedido p ON pc.num_pedido = p.num_pedido
    INNER JOIN ComercioAfiliado ca ON p.cedula_comercio = ca.cedula_juridica
    LEFT JOIN Repartidor r ON p.id_repartidor = r.id
    WHERE p.estado = ''Finalizado''
    GROUP BY c.nombre, ca.nombre, r.nombre, r.apellido1;
    ')
    PRINT 'Vista vista_reporte_consolidacion creada.'
END

-- Vista 2: Reporte de Ventas por Afiliado
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[vista_reporte_ventas]') AND type = 'V')
BEGIN
    EXEC('CREATE VIEW [dbo].[vista_reporte_ventas] AS
    SELECT 
        ca.nombre AS NombreAfiliado,
        COUNT(p.num_pedido) AS TotalVentas,
        SUM(p.monto_total) AS MontoTotalVentas,
        CAST(SUM(p.monto_total) * 0.05 AS DECIMAL(10,2)) AS MontoACancelarUbyTec,
        CAST(SUM(p.monto_total) * 0.95 AS DECIMAL(10,2)) AS MontoNeto
    FROM ComercioAfiliado ca
    LEFT JOIN Pedido p ON ca.cedula_juridica = p.cedula_comercio
    WHERE p.estado = ''Finalizado'' OR p.estado IS NULL
    GROUP BY ca.nombre;
    ')
    PRINT 'Vista vista_reporte_ventas creada.'
END

-- Vista 3: Estadísticas de Repartidores
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[vista_estadisticas_repartidores]') AND type = 'V')
BEGIN
    EXEC('CREATE VIEW [dbo].[vista_estadisticas_repartidores] AS
    SELECT 
        r.id AS IDRepartidor,
        r.nombre + ' + CHAR(32) + ' + r.apellido1 + ISNULL(' + CHAR(32) + ' + r.apellido2, '''') AS NombreCompleto,
        r.usuario,
        r.correo,
        ISNULL(dr.provincia, ''N/A'') AS Provincia,
        ISNULL(dr.canton, ''N/A'') AS Canton,
        ISNULL(dr.distrito, ''N/A'') AS Distrito,
        COUNT(DISTINCT p.num_pedido) AS TotalEntregas,
        COUNT(DISTINCT CASE WHEN p.estado = ''Finalizado'' THEN p.num_pedido END) AS EntregasCompletadas,
        COUNT(DISTINCT CASE WHEN p.estado = ''En camino'' THEN p.num_pedido END) AS EntregasEnCurso,
        CAST(SUM(CASE WHEN p.estado = ''Finalizado'' THEN p.monto_total ELSE 0 END) AS DECIMAL(10,2)) AS DineroTotalMovido
    FROM Repartidor r
    LEFT JOIN DireccionRepartidor dr ON r.id = dr.id_repartidor
    LEFT JOIN Pedido p ON r.id = p.id_repartidor
    GROUP BY r.id, r.nombre, r.apellido1, r.apellido2, r.usuario, r.correo, dr.provincia, dr.canton, dr.distrito;
    ')
    PRINT 'Vista vista_estadisticas_repartidores creada.'
END

-- ============================================================================
-- CREAR STORED PROCEDURES
-- ============================================================================

-- SP 1: Asignación de Pedidos a Repartidor (OBLIGATORIO)
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_AsignarPedidoAlRepartidor')
BEGIN
    DROP PROCEDURE sp_AsignarPedidoAlRepartidor
END

EXEC('
CREATE PROCEDURE sp_AsignarPedidoAlRepartidor
    @num_pedido INT,
    @cedula_comercio NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM Pedido WHERE num_pedido = @num_pedido)
        BEGIN
            THROW 50001, ''El pedido especificado no existe.'', 1;
        END;

        IF NOT EXISTS (SELECT 1 FROM ComercioAfiliado WHERE cedula_juridica = @cedula_comercio)
        BEGIN
            THROW 50002, ''El comercio especificado no existe.'', 1;
        END;

        DECLARE @provincia_comercio NVARCHAR(50);
        DECLARE @canton_comercio NVARCHAR(50);
        DECLARE @distrito_comercio NVARCHAR(50);

        SELECT 
            @provincia_comercio = provincia,
            @canton_comercio = canton,
            @distrito_comercio = distrito
        FROM DireccionComercio
        WHERE id_comercio = @cedula_comercio;

        DECLARE @id_repartidor_asignado INT;

        SELECT TOP 1 @id_repartidor_asignado = r.id
        FROM Repartidor r
        INNER JOIN DireccionRepartidor dr ON r.id = dr.id_repartidor
        WHERE r.id NOT IN (
            SELECT id_repartidor FROM Pedido WHERE id_repartidor IS NOT NULL AND estado != ''Finalizado''
        )
        ORDER BY
            CASE WHEN dr.distrito = @distrito_comercio THEN 1 ELSE 0 END DESC,
            CASE WHEN dr.canton = @canton_comercio AND dr.distrito != @distrito_comercio THEN 1 ELSE 0 END DESC,
            CASE WHEN dr.provincia = @provincia_comercio AND dr.canton != @canton_comercio THEN 1 ELSE 0 END DESC;

        IF @id_repartidor_asignado IS NULL
        BEGIN
            THROW 50003, ''No hay repartidores disponibles en este momento.'', 1;
        END;

        UPDATE Pedido
        SET 
            id_repartidor = @id_repartidor_asignado,
            estado = ''En camino''
        WHERE num_pedido = @num_pedido;

        COMMIT TRANSACTION;

        SELECT 
            @num_pedido AS NumPedido,
            @id_repartidor_asignado AS RepartidorAsignado,
            ''Asignación exitosa'' AS Resultado;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE @ErrorNumber INT = ERROR_NUMBER();
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH;
END;
')

PRINT 'Stored Procedure sp_AsignarPedidoAlRepartidor creado.'

-- SP 2: Recepción de Pedido (OBLIGATORIO)
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_RecepcionPedido')
BEGIN
    DROP PROCEDURE sp_RecepcionPedido
END

EXEC('
CREATE PROCEDURE sp_RecepcionPedido
    @num_pedido INT,
    @cedula_cliente INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM Pedido WHERE num_pedido = @num_pedido)
        BEGIN
            THROW 50001, ''El pedido especificado no existe.'', 1;
        END;

        IF NOT EXISTS (SELECT 1 FROM Cliente WHERE cedula = @cedula_cliente)
        BEGIN
            THROW 50002, ''El cliente especificado no existe.'', 1;
        END;

        IF NOT EXISTS (
            SELECT 1 FROM PedidosCliente 
            WHERE num_pedido = @num_pedido 
            AND cedula_cliente = @cedula_cliente
        )
        BEGIN
            THROW 50003, ''El pedido no pertenece al cliente especificado.'', 1;
        END;

        DECLARE @id_repartidor INT;
        DECLARE @cedula_comercio NVARCHAR(20);
        DECLARE @monto_total DECIMAL(10,2);
        DECLARE @costo_servicio DECIMAL(10,2);
        DECLARE @monto_comercio DECIMAL(10,2);

        SELECT 
            @id_repartidor = id_repartidor,
            @cedula_comercio = cedula_comercio,
            @monto_total = monto_total
        FROM Pedido
        WHERE num_pedido = @num_pedido;

        IF @id_repartidor IS NULL
        BEGIN
            THROW 50004, ''El pedido no tiene repartidor asignado.'', 1;
        END;

        SET @costo_servicio = @monto_total * 0.05;
        SET @monto_comercio = @monto_total - @costo_servicio;

        UPDATE Pedido
        SET estado = ''Finalizado''
        WHERE num_pedido = @num_pedido;

        COMMIT TRANSACTION;

        SELECT 
            @num_pedido AS NumPedido,
            @cedula_cliente AS Cliente,
            @cedula_comercio AS Comercio,
            @id_repartidor AS Repartidor,
            @monto_total AS MontoTotal,
            @costo_servicio AS CostoServicio,
            @monto_comercio AS MontoComercio,
            ''Pedido recibido exitosamente'' AS Resultado;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE @ErrorNumber INT = ERROR_NUMBER();
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH;
END;
')

PRINT 'Stored Procedure sp_RecepcionPedido creado.'

-- SP 3: Obtener Productos por Pedido
IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'ObtenerProductosPorPedido')
BEGIN
    DROP PROCEDURE ObtenerProductosPorPedido
END

EXEC('
CREATE PROCEDURE ObtenerProductosPorPedido
    @pedido_id INT
AS
BEGIN
    SELECT 
        pp.num_pedido,
        pp.id_producto,
        p.nombre AS NombreProducto,
        p.categoria,
        p.precio
    FROM ProductosPedidos pp
    INNER JOIN Producto p ON pp.id_producto = p.id
    WHERE pp.num_pedido = @pedido_id;
END;
')

PRINT 'Stored Procedure ObtenerProductosPorPedido creado.'

-- ============================================================================
-- CREAR TRIGGERS
-- ============================================================================

-- Trigger 1: Auditoría de cambios de estado de pedidos
IF EXISTS (SELECT 1 FROM sys.triggers WHERE name = 'trigger_AuditoriaEstadoPedidos')
BEGIN
    DROP TRIGGER trigger_AuditoriaEstadoPedidos
END

EXEC('
CREATE TRIGGER trigger_AuditoriaEstadoPedidos
ON Pedido
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TransitionValid BIT;
    DECLARE @estadoAnterior NVARCHAR(50);
    DECLARE @estadoNuevo NVARCHAR(50);
    DECLARE @num_pedido INT;

    DECLARE cambios_cursor CURSOR FOR
    SELECT 
        I.num_pedido,
        ISNULL(D.estado, ''Nuevo''),
        I.estado
    FROM INSERTED I
    LEFT JOIN DELETED D ON I.num_pedido = D.num_pedido;

    OPEN cambios_cursor;
    FETCH NEXT FROM cambios_cursor INTO @num_pedido, @estadoAnterior, @estadoNuevo;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @TransitionValid = 1;

        IF @estadoAnterior != @estadoNuevo AND @estadoAnterior != ''Nuevo''
        BEGIN
            IF (@estadoAnterior = ''Pendiente'' AND @estadoNuevo NOT IN (''Preparado'', ''Cancelado''))
                SET @TransitionValid = 0;
            ELSE IF (@estadoAnterior = ''Preparado'' AND @estadoNuevo NOT IN (''En camino'', ''Cancelado''))
                SET @TransitionValid = 0;
            ELSE IF (@estadoAnterior = ''En camino'' AND @estadoNuevo NOT IN (''Finalizado'', ''Cancelado''))
                SET @TransitionValid = 0;
            ELSE IF (@estadoAnterior IN (''Finalizado'', ''Cancelado''))
                SET @TransitionValid = 0;

            IF @TransitionValid = 0
            BEGIN
                RAISERROR(''Cambio de estado inválido: no se permite pasar de %s a %s'', 16, 1, @estadoAnterior, @estadoNuevo);
                ROLLBACK;
                CLOSE cambios_cursor;
                DEALLOCATE cambios_cursor;
                RETURN;
            END;

            INSERT INTO AuditoriaCambiosEstadoPedido (num_pedido, estado_anterior, estado_nuevo)
            VALUES (@num_pedido, @estadoAnterior, @estadoNuevo);
        END;

        FETCH NEXT FROM cambios_cursor INTO @num_pedido, @estadoAnterior, @estadoNuevo;
    END;

    CLOSE cambios_cursor;
    DEALLOCATE cambios_cursor;
END;
')

PRINT 'Trigger trigger_AuditoriaEstadoPedidos creado.'

-- ============================================================================
-- RESUMEN DE INSTALACIÓN
-- ============================================================================

PRINT ''
PRINT '======================================'
PRINT 'INSTALACIÓN COMPLETADA EXITOSAMENTE'
PRINT '======================================'
PRINT 'Componentes instalados:'
PRINT '- Tablas de auditoría: AuditoriaCambiosEstadoPedido'
PRINT '- Vistas: 3 (consolidación, ventas, estadísticas repartidores)'
PRINT '- Stored Procedures: 3 (asignación pedidos, recepción pedidos, obtener productos)'
PRINT '- Triggers: 1 (auditoría de cambios de estado)'
PRINT ''
PRINT 'A continuación ejecutar: poblacion-tablas-uby.sql'
PRINT '======================================'
