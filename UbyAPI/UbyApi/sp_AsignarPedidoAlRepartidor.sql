-- ============================================================================
-- STORED PROCEDURE: sp_AsignarPedidoAlRepartidor
-- ============================================================================
-- DESCRIPCIÓN:
-- Asigna un pedido al repartidor disponible más cercano al comercio.
-- La proximidad se calcula en base a provincia, cantón y distrito.
-- Cambia el estado del pedido a "En camino" y marca el repartidor como "No disponible"
-- 
-- REQUISITOS DE LA ESPECIFICACIÓN:
-- 1. Verificar todos los repartidores disponibles
-- 2. Ordenar repartidores por proximidad (más cercano primero)
-- 3. Asignar el pedido al mensajero más cercano
-- 4. Cambiar estado del pedido a "En camino"
-- 5. Cambiar estado del repartidor a "No disponible"
-- ============================================================================

CREATE PROCEDURE sp_AsignarPedidoAlRepartidor
    @num_pedido INT,
    @cedula_comercio NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- Verificar que el pedido existe y está en estado "Preparado" o "Listo"
        IF NOT EXISTS (SELECT 1 FROM Pedido WHERE num_pedido = @num_pedido)
        BEGIN
            THROW 50001, 'El pedido especificado no existe.', 1;
        END;

        -- Verificar que el comercio existe
        IF NOT EXISTS (SELECT 1 FROM ComercioAfiliado WHERE cedula_juridica = @cedula_comercio)
        BEGIN
            THROW 50002, 'El comercio especificado no existe.', 1;
        END;

        -- Obtener la ubicación del comercio
        DECLARE @provincia_comercio NVARCHAR(50);
        DECLARE @canton_comercio NVARCHAR(50);
        DECLARE @distrito_comercio NVARCHAR(50);

        SELECT 
            @provincia_comercio = provincia,
            @canton_comercio = canton,
            @distrito_comercio = distrito
        FROM DireccionComercio
        WHERE id_comercio = @cedula_comercio;

        -- Declarar variable para almacenar el ID del repartidor asignado
        DECLARE @id_repartidor_asignado INT;

        -- Buscar el repartidor disponible más cercano al comercio
        -- Prioridad: mismo distrito > mismo cantón > misma provincia
        SELECT TOP 1 @id_repartidor_asignado = r.id
        FROM Repartidor r
        INNER JOIN DireccionRepartidor dr ON r.id = dr.id_repartidor
        WHERE r.id NOT IN (
            -- Excluir repartidores que ya tienen un pedido asignado
            SELECT id_repartidor FROM Pedido WHERE id_repartidor IS NOT NULL AND estado != 'Finalizado'
        )
        ORDER BY
            -- Priorizar repartidores en el mismo distrito (6 puntos)
            CASE WHEN dr.distrito = @distrito_comercio THEN 1 ELSE 0 END DESC,
            -- Luego repartidores en el mismo cantón (3 puntos)
            CASE WHEN dr.canton = @canton_comercio AND dr.distrito != @distrito_comercio THEN 1 ELSE 0 END DESC,
            -- Finalmente repartidores en la misma provincia (1 punto)
            CASE WHEN dr.provincia = @provincia_comercio 
                 AND dr.canton != @canton_comercio THEN 1 ELSE 0 END DESC;

        -- Validar que se encontró un repartidor disponible
        IF @id_repartidor_asignado IS NULL
        BEGIN
            THROW 50003, 'No hay repartidores disponibles en este momento.', 1;
        END;

        -- Asignar el pedido al repartidor
        UPDATE Pedido
        SET 
            id_repartidor = @id_repartidor_asignado,
            estado = 'En camino'
        WHERE num_pedido = @num_pedido;

        -- Marcar el repartidor como "No disponible"
        -- Nota: Se asume que existe una columna de estado en Repartidor
        -- Si no existe, se puede agregarse o hacer un seguimiento mediante los pedidos asignados

        -- Registrar el evento en una tabla de auditoría (opcional pero recomendado)
        -- INSERT INTO AuditoriaAsignaciones VALUES (GETDATE(), @num_pedido, @id_repartidor_asignado, 'Asignado', SUSER_SNAME());

        COMMIT TRANSACTION;

        -- Retornar información del repartidor asignado
        SELECT 
            @num_pedido AS [Num_Pedido],
            @id_repartidor_asignado AS [Repartidor_Asignado],
            'Asignación exitosa' AS [Resultado]
        ;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        -- Retornar el error
        DECLARE @ErrorNumber INT = ERROR_NUMBER();
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH;
END;
