USE Venta_Vehiculos;
GO

-- Crear la llave foránea entre Cliente y AspNetUsers
IF NOT EXISTS (
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = 'FK_Cliente_AspNetUsers_UsuarioId'
)
BEGIN
    ALTER TABLE dbo.Cliente
    ADD CONSTRAINT FK_Cliente_AspNetUsers_UsuarioId
    FOREIGN KEY (UsuarioId)
    REFERENCES dbo.AspNetUsers(Id)
    ON DELETE SET NULL;
END;
GO

-- Crear índice único filtrado para UsuarioId
IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'UX_Cliente_UsuarioId'
      AND object_id = OBJECT_ID('dbo.Cliente')
)
BEGIN
    CREATE UNIQUE INDEX UX_Cliente_UsuarioId
    ON dbo.Cliente(UsuarioId)
    WHERE UsuarioId IS NOT NULL;
END;
GO

-- Verificar la llave foránea
SELECT
    fk.name AS NombreLlaveForanea,
    OBJECT_NAME(fkc.parent_object_id) AS TablaOrigen,
    COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS ColumnaOrigen,
    OBJECT_NAME(fkc.referenced_object_id) AS TablaDestino,
    COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id) AS ColumnaDestino,
    fk.delete_referential_action_desc AS AccionAlEliminar
FROM sys.foreign_keys fk
INNER JOIN sys.foreign_key_columns fkc
    ON fk.object_id = fkc.constraint_object_id
WHERE fk.name = 'FK_Cliente_AspNetUsers_UsuarioId';
GO

-- Verificar el índice único filtrado
SELECT
    name AS NombreIndice,
    is_unique AS EsUnico,
    has_filter AS TieneFiltro,
    filter_definition AS CondicionFiltro
FROM sys.indexes
WHERE name = 'UX_Cliente_UsuarioId'
  AND object_id = OBJECT_ID('dbo.Cliente');
GO
