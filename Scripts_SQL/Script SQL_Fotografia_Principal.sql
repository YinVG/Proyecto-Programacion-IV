
USE Venta_Vehiculos;
GO

IF COL_LENGTH('dbo.Fotografia', 'EsPrincipal') IS NULL
BEGIN
    ALTER TABLE dbo.Fotografia
    ADD EsPrincipal BIT NOT NULL
        CONSTRAINT DF_Fotografia_EsPrincipal DEFAULT (0);
END;
GO

-- Asignar una principal a cada publicación con fotografías.
-- Conservar la principal existente cuando corresponda.

WITH FotografiasOrdenadas AS
(
    SELECT FotografiaId,
           EsPrincipal,
           ROW_NUMBER() OVER
           (
               PARTITION BY PublicacionId
               ORDER BY EsPrincipal DESC, FotografiaId
           ) AS Numero
    FROM dbo.Fotografia
)
UPDATE FotografiasOrdenadas
SET EsPrincipal = CASE
    WHEN Numero = 1 THEN 1
    ELSE 0
END;
GO

-- Impedir que una publicación tenga dos fotos principales.

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = 'UX_Fotografia_Principal'
      AND object_id = OBJECT_ID('dbo.Fotografia')
)
BEGIN
    CREATE UNIQUE INDEX UX_Fotografia_Principal
    ON dbo.Fotografia (PublicacionId)
    WHERE EsPrincipal = 1;
END;
GO

SELECT FotografiaId,
       PublicacionId,
       RutaFotografia,
       EsPrincipal
FROM dbo.Fotografia;
