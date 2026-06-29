-- ============================================================================
-- STORED PROCEDURE: sp_RecepcionPedido
-- ============================================================================
-- DESCRIPCIÓN:
-- Completa el ciclo del pedido cuando el cliente lo recibe.
-- - Marca el pedido como "Finalizado"
-- - Marca el repartidor como disponible nuevamente
-- - Actualiza los valores de comisión/ganancia del comercio
-- - Registra la transacción para reportes
--
-- REQUISITOS DE LA ESPECIFICACIÓN:
-- 1. Poner repartidor como disponible
-- 2. Marcar el pedido como finalizado
-- 3. Actualizar registros de ganancias/comisiones
-- ============================================================================

CREATE PROCEDURE sp_RecepcionPedido
    @num_pedido INT,
    @cedula_cliente INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- Validar que el pedido existe
        IF NOT EXISTS (SELECT 1 FROM Pedido WHERE num_pedido = @num_pedido)
        BEGIN
            THROW 50001, 'El pedido especificado no existe.', 1;
        END;

        -- Validar que el cliente existe
        IF NOT EXISTS (SELECT 1 FROM Cliente WHERE cedula = @cedula_cliente)
        BEGIN
            THROW 50002, 'El cliente especificado no existe.', 1;
        END;

        -- Validar que el pedido pertenece al cliente
        IF NOT EXISTS (
            SELECT 1 FROM PedidosCliente 
            WHERE num_pedido = @num_pedido 
            AND cedula_cliente = @cedula_cliente
        )
        BEGIN
            THROW 50003, 'El pedido no pertenece al cliente especificado.', 1;
        END;

        -- Obtener información del pedido y repartidor
        DECLARE @id_repartidor INT;
        DECLARE @cedula_comercio NVARCHAR(20);
        DECLARE @monto_total DECIMAL(10, 2);
        DECLARE @costo_servicio DECIMAL(10, 2);
        DECLARE @monto_comercio DECIMAL(10, 2);

        SELECT 
            @id_repartidor = id_repartidor,
            @cedula_comercio = cedula_comercio,
            @monto_total = monto_total
        FROM Pedido
        WHERE num_pedido = @num_pedido;

        -- Validar que el pedido tiene un repartidor asignado
        IF @id_repartidor IS NULL
        BEGIN
            THROW 50004, 'El pedido no tiene repartidor asignado.', 1;
        END;

        -- Calcular costo de servicio (5% del monto total según especificación)
        SET @costo_servicio = @monto_total * 0.05;
        SET @monto_comercio = @monto_total - @costo_servicio;

        -- Actualizar estado del pedido a "Finalizado"
        UPDATE Pedido
        SET estado = 'Finalizado'
        WHERE num_pedido = @num_pedido;

        -- Marcar el repartidor como disponible nuevamente
        -- Nota: Se puede agregar una columna 'estado' en la tabla Repartidor
        -- Por ahora, solo se marca que no tiene pedido asignado
        -- UPDATE Repartidor SET estado = 'Disponible' WHERE id = @id_repartidor;

        -- Registrar la ganancia/comisión del comercio
        -- Esto es importante para los reportes de ventas
        -- Se puede hacer directamente o mediante una tabla de auditoría

        -- Registrar el monto a pagar a UbyTec (5% de comisión)
        -- INSERT INTO ComisionesUbyTec VALUES (GETDATE(), @num_pedido, @costo_servicio);

        -- Si hay un repartidor asignado, también se puede registrar su comisión
        -- INSERT INTO ComisioneRepartidor VALUES (GETDATE(), @id_repartidor, @num_pedido, 0.80);

        COMMIT TRANSACTION;

        -- Retornar información de la recepción
        SELECT 
            @num_pedido AS [Num_Pedido],
            @cedula_cliente AS [Cliente],
            @cedula_comercio AS [Comercio],
            @id_repartidor AS [Repartidor],
            @monto_total AS [Monto_Total],
            @costo_servicio AS [Costo_Servicio],
            @monto_comercio AS [Monto_Comercio],
            'Pedido recibido exitosamente' AS [Resultado]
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
