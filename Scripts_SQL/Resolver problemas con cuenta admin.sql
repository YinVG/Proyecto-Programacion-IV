INSERT INTO Cliente
    (UsuarioId, Nombre, Apellido1, Apellido2, Correo, FechaRegistro, Estado)
SELECT
    Id,
    'Administrador',
    'Tienda',
    '',
    Email,
    GETDATE(),
    1
FROM AspNetUsers
WHERE Email = 'admin@tienda.com'
AND NOT EXISTS (
    SELECT 1
    FROM Cliente
    WHERE Cliente.UsuarioId = AspNetUsers.Id
);