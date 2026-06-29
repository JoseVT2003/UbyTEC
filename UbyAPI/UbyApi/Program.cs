using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using UbyApi.Data;
using UbyApi.Models;
using UbyApi.Services;
var builder = WebApplication.CreateBuilder(args);

//MongoDB
builder.Services.Configure<UbyTableSettings>(
    builder.Configuration.GetSection("Uby_Table"));

builder.Services.AddSingleton<UbyTableService>();

// Obtener la cadena de conexión
var connectionString = builder.Configuration.GetConnectionString("SqlServerConnection");

// Configurar los DbContext dentro del contenedor de inyección de dependencias (DI)
builder.Services.AddDbContext<AdministradorContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<PedidosClienteContextSQL>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<ValidacionComercioContextSQL>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<ClienteContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<ReporteVentasContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<ReporteConsolidadoContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<UltimaCompraContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<RecepcionPedidoContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDbContext<ComercioAfiliadoContext>(options =>
    options.UseSqlServer(connectionString)
           .EnableSensitiveDataLogging()
           .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));



builder.Services.AddDbContext<DireccionAdministradorContext>(options =>
    options.UseSqlServer(connectionString));


builder.Services.AddDbContext<DireccionComercioContext>(options =>
    options.UseSqlServer(connectionString)
           .EnableSensitiveDataLogging()
           .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));


builder.Services.AddDbContext<DireccionPedidoContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<DireccionRepartidorContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<DireccionClienteContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<PedidoContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<ProductoContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<ProductosComercioContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<ProductosPedidosContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<RepartidorContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<TarjetaCreditoContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<TelefonoAdminContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<TelefonoClienteContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<TelefonoComercioContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<TelefonoRepartidorContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<TipoComercioContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<DireccionClienteContext>(options =>
    options.UseSqlServer(connectionString));

// Registrar el servicio de Feedback MongoDB
builder.Services.AddScoped<FeedbackService>();

// Configurar servicios
builder.Services.AddControllers();

// Configurar Swagger/OpenAPI con documentación mejorada
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "UbyTec API",
        Version = "v1.0",
        Description = "API para la plataforma de delivery de comida UbyTec",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Soporte UbyTec",
            Email = "soporte@ubytec.com"
        }
    });
});

var app = builder.Build();

// Bootstrap: crea la base de datos y el schema si se arranca con SQL Server fresco
{
    var masterConnStr = connectionString!.Replace(
        "Initial Catalog=ubybase", "Initial Catalog=master",
        StringComparison.OrdinalIgnoreCase);
    try
    {
        using var masterConn = new SqlConnection(masterConnStr);
        masterConn.Open();
        var cmd = masterConn.CreateCommand();
        cmd.CommandText = "IF DB_ID('ubybase') IS NULL CREATE DATABASE ubybase;";
        cmd.ExecuteNonQuery();
        Console.WriteLine("Database 'ubybase' lista.");
    }
    catch (Exception ex) { Console.WriteLine($"Bootstrap DB: {ex.Message}"); }

    try
    {
        using var conn = new SqlConnection(connectionString);
        conn.Open();
        foreach (var stmt in new[]
        {
            "IF OBJECT_ID('Administrador','U') IS NULL CREATE TABLE Administrador (cedula INT PRIMARY KEY, usuario NVARCHAR(50) UNIQUE NOT NULL, password NVARCHAR(200) NOT NULL, nombre NVARCHAR(50) NOT NULL, apellido1 NVARCHAR(50) NOT NULL, apellido2 NVARCHAR(50), correo NVARCHAR(100) NULL)",
            "IF OBJECT_ID('TipoComercio','U') IS NULL CREATE TABLE TipoComercio (id INT IDENTITY(1,1) PRIMARY KEY, nombre NVARCHAR(50) NOT NULL)",
            "IF OBJECT_ID('Repartidor','U') IS NULL CREATE TABLE Repartidor (id INT PRIMARY KEY, password NVARCHAR(200) NOT NULL, usuario NVARCHAR(50) UNIQUE NOT NULL, nombre NVARCHAR(50) NOT NULL, apellido1 NVARCHAR(50) NOT NULL, apellido2 NVARCHAR(50), correo NVARCHAR(100) NOT NULL, disponible NVARCHAR(50) NOT NULL DEFAULT 'Disponible')",
            "IF OBJECT_ID('Cliente','U') IS NULL CREATE TABLE Cliente (cedula INT PRIMARY KEY, password NVARCHAR(200) NOT NULL, nombre NVARCHAR(50) NOT NULL, usuario NVARCHAR(50) NOT NULL, apellido1 NVARCHAR(50) NOT NULL, apellido2 NVARCHAR(50), correo NVARCHAR(100) NOT NULL, fecha_nacimiento DATE)",
            "IF OBJECT_ID('Producto','U') IS NULL CREATE TABLE Producto (id INT IDENTITY(1,1) PRIMARY KEY, nombre NVARCHAR(100) NOT NULL, categoria NVARCHAR(50), precio DECIMAL(10,2) NOT NULL)",
            "IF OBJECT_ID('ComercioAfiliado','U') IS NULL CREATE TABLE ComercioAfiliado (cedula_juridica NVARCHAR(20) PRIMARY KEY, nombre NVARCHAR(100) NOT NULL, correo NVARCHAR(100) NOT NULL, SINPE NVARCHAR(50), id_tipo INT, cedula_admin INT, FOREIGN KEY (id_tipo) REFERENCES TipoComercio(id), FOREIGN KEY (cedula_admin) REFERENCES Administrador(cedula))",
            "IF OBJECT_ID('Pedido','U') IS NULL CREATE TABLE Pedido (num_pedido INT IDENTITY(1,1) PRIMARY KEY, nombre NVARCHAR(100) NOT NULL, estado NVARCHAR(50), monto_total DECIMAL(10,2) NOT NULL, id_repartidor INT, cedula_comercio NVARCHAR(20), FOREIGN KEY (id_repartidor) REFERENCES Repartidor(id), FOREIGN KEY (cedula_comercio) REFERENCES ComercioAfiliado(cedula_juridica))",
            "IF OBJECT_ID('ProductosPedidos','U') IS NULL CREATE TABLE ProductosPedidos (num_pedido INT, id_producto INT, PRIMARY KEY (num_pedido, id_producto), FOREIGN KEY (num_pedido) REFERENCES Pedido(num_pedido), FOREIGN KEY (id_producto) REFERENCES Producto(id))",
            "IF OBJECT_ID('PedidosCliente','U') IS NULL CREATE TABLE PedidosCliente (num_pedido INT, cedula_cliente INT, feedback NVARCHAR(600), PRIMARY KEY (num_pedido, cedula_cliente), FOREIGN KEY (num_pedido) REFERENCES Pedido(num_pedido), FOREIGN KEY (cedula_cliente) REFERENCES Cliente(cedula))",
            "IF OBJECT_ID('ValidacionComercio','U') IS NULL CREATE TABLE ValidacionComercio (cedula_comercio NVARCHAR(20) PRIMARY KEY, cedula_admin INT, estado NVARCHAR(50), FOREIGN KEY (cedula_admin) REFERENCES Administrador(cedula), FOREIGN KEY (cedula_comercio) REFERENCES ComercioAfiliado(cedula_juridica))",
            "IF OBJECT_ID('ProductosComercio','U') IS NULL CREATE TABLE ProductosComercio (cedula_comercio NVARCHAR(20), id_producto INT, PRIMARY KEY (cedula_comercio, id_producto), FOREIGN KEY (cedula_comercio) REFERENCES ComercioAfiliado(cedula_juridica), FOREIGN KEY (id_producto) REFERENCES Producto(id))",
            "IF OBJECT_ID('TarjetaCredito','U') IS NULL CREATE TABLE TarjetaCredito (numero_tarjeta BIGINT PRIMARY KEY, cedula_cliente INT, fecha_vencimiento DATE, cvv INT, FOREIGN KEY (cedula_cliente) REFERENCES Cliente(cedula))",
            "IF OBJECT_ID('TelefonoAdmin','U') IS NULL CREATE TABLE TelefonoAdmin (cedula_admin INT, telefono NVARCHAR(20), PRIMARY KEY (cedula_admin, telefono), FOREIGN KEY (cedula_admin) REFERENCES Administrador(cedula))",
            "IF OBJECT_ID('TelefonoRepartidor','U') IS NULL CREATE TABLE TelefonoRepartidor (cedula_repartidor INT, telefono NVARCHAR(20), PRIMARY KEY (cedula_repartidor, telefono), FOREIGN KEY (cedula_repartidor) REFERENCES Repartidor(id))",
            "IF OBJECT_ID('TelefonoCliente','U') IS NULL CREATE TABLE TelefonoCliente (cedula_cliente INT, telefono NVARCHAR(20), PRIMARY KEY (cedula_cliente, telefono), FOREIGN KEY (cedula_cliente) REFERENCES Cliente(cedula))",
            "IF OBJECT_ID('TelefonoComercio','U') IS NULL CREATE TABLE TelefonoComercio (cedula_comercio NVARCHAR(20), telefono NVARCHAR(20), PRIMARY KEY (cedula_comercio, telefono), FOREIGN KEY (cedula_comercio) REFERENCES ComercioAfiliado(cedula_juridica))",
            "IF OBJECT_ID('DireccionComercio','U') IS NULL CREATE TABLE DireccionComercio (id_comercio NVARCHAR(20) PRIMARY KEY, provincia NVARCHAR(50), canton NVARCHAR(50), distrito NVARCHAR(50), FOREIGN KEY (id_comercio) REFERENCES ComercioAfiliado(cedula_juridica))",
            "IF OBJECT_ID('DireccionAdministrador','U') IS NULL CREATE TABLE DireccionAdministrador (id_admin INT PRIMARY KEY, provincia NVARCHAR(50), canton NVARCHAR(50), distrito NVARCHAR(50), FOREIGN KEY (id_admin) REFERENCES Administrador(cedula))",
            "IF OBJECT_ID('DireccionPedido','U') IS NULL CREATE TABLE DireccionPedido (id_pedido INT PRIMARY KEY, provincia NVARCHAR(50), canton NVARCHAR(50), distrito NVARCHAR(50), FOREIGN KEY (id_pedido) REFERENCES Pedido(num_pedido))",
            "IF OBJECT_ID('DireccionRepartidor','U') IS NULL CREATE TABLE DireccionRepartidor (id_repartidor INT PRIMARY KEY, provincia NVARCHAR(50), canton NVARCHAR(50), distrito NVARCHAR(50), FOREIGN KEY (id_repartidor) REFERENCES Repartidor(id))",
            "IF OBJECT_ID('DireccionCliente','U') IS NULL CREATE TABLE DireccionCliente (id_cliente INT PRIMARY KEY, provincia NVARCHAR(50), canton NVARCHAR(50), distrito NVARCHAR(50), FOREIGN KEY (id_cliente) REFERENCES Cliente(cedula))",
        })
        {
            var schemaCmd = conn.CreateCommand();
            schemaCmd.CommandText = stmt;
            schemaCmd.ExecuteNonQuery();
        }
        Console.WriteLine("Schema bootstrap completo.");
    }
    catch (Exception ex) { Console.WriteLine($"Bootstrap Schema: {ex.Message}"); }
}

// Migración automática: añade columnas faltantes sin perder datos
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AdministradorContext>();
    try
    {
        // Batch 1: columnas faltantes
        db.Database.ExecuteSqlRaw(@"
            IF NOT EXISTS (
                SELECT 1 FROM sys.columns
                WHERE object_id = OBJECT_ID(N'Administrador') AND name = N'correo'
            )
                ALTER TABLE Administrador ADD correo NVARCHAR(100) NULL;

            IF NOT EXISTS (
                SELECT 1 FROM sys.columns
                WHERE object_id = OBJECT_ID(N'Repartidor') AND name = N'disponible'
            )
                ALTER TABLE Repartidor ADD disponible NVARCHAR(50) NOT NULL DEFAULT 'Disponible';

            -- Hashear passwords en texto plano (SHA2_256 = 64 chars hex exactos)
            UPDATE Administrador
            SET password = CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', password), 2)
            WHERE LEN(password) <> 64;

            UPDATE Cliente
            SET password = CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', password), 2)
            WHERE LEN(password) <> 64;

            UPDATE Repartidor
            SET password = CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', password), 2)
            WHERE LEN(password) <> 64;
        ");

        // Batch 2: CREATE/ALTER PROCEDURE debe ser el único statement del batch
        db.Database.ExecuteSqlRaw(@"
            CREATE OR ALTER PROCEDURE clave_repartidor
                @Usuario  NVARCHAR(50),
                @Password NVARCHAR(50)
            AS
            BEGIN
                SET NOCOUNT ON;
                DECLARE @HashPassword NVARCHAR(64) = CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', @Password), 2);
                IF EXISTS (
                    SELECT 1 FROM Repartidor
                    WHERE usuario = @Usuario AND password = @HashPassword
                )
                BEGIN
                    SELECT * FROM Repartidor WHERE usuario = @Usuario;
                END
                ELSE
                BEGIN
                    SELECT -1 AS id,
                           '-1' AS usuario,
                           '-1' AS password,
                           '-1' AS nombre,
                           '-1' AS apellido1,
                           '-1' AS apellido2,
                           '-1' AS correo,
                           '-1' AS disponible;
                END
            END
        ");

        // Batch 3: clave_cliente (necesaria para login de clientes)
        db.Database.ExecuteSqlRaw(@"
            CREATE OR ALTER PROCEDURE clave_cliente
                @Usuario  NVARCHAR(50),
                @Password NVARCHAR(50)
            AS
            BEGIN
                SET NOCOUNT ON;
                DECLARE @HashPassword NVARCHAR(64) = CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', @Password), 2);
                IF EXISTS (
                    SELECT 1 FROM Cliente
                    WHERE usuario = @Usuario AND password = @HashPassword
                )
                BEGIN
                    SELECT * FROM Cliente WHERE usuario = @Usuario;
                END
                ELSE
                BEGIN
                    SELECT -1 AS cedula,
                           '-1' AS usuario,
                           '-1' AS password,
                           '-1' AS nombre,
                           '-1' AS apellido1,
                           '-1' AS apellido2,
                           '-1' AS correo,
                           GETDATE() AS fecha_nacimiento;
                END
            END
        ");

        // Batch 4: clave_administrador
        db.Database.ExecuteSqlRaw(@"
            CREATE OR ALTER PROCEDURE clave_administrador
                @Usuario  NVARCHAR(50),
                @Password NVARCHAR(50)
            AS
            BEGIN
                SET NOCOUNT ON;
                DECLARE @HashPassword NVARCHAR(64) = CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', @Password), 2);
                IF EXISTS (
                    SELECT 1 FROM Administrador
                    WHERE usuario = @Usuario AND password = @HashPassword
                )
                BEGIN
                    SELECT * FROM Administrador WHERE usuario = @Usuario;
                END
                ELSE
                BEGIN
                    SELECT -1 AS cedula,
                           '-1' AS usuario,
                           '-1' AS password,
                           '-1' AS nombre,
                           '-1' AS apellido1,
                           '-1' AS apellido2,
                           NULL AS correo;
                END
            END
        ");

        // Batch 5: vistas para reportes y afiliados
        db.Database.ExecuteSqlRaw(@"
            CREATE OR ALTER VIEW vista_reporte_ventas AS
            SELECT
                c.nombre AS Afiliado,
                COUNT(p.nombre) AS Compras,
                SUM(p.monto_total) AS Monto_Total,
                SUM(p.monto_total) * 0.13 AS Monto_Servicio
            FROM [dbo].[ComercioAfiliado] c
            JOIN [dbo].[Pedido] p ON c.cedula_juridica = p.cedula_comercio
            GROUP BY c.nombre
        ");

        db.Database.ExecuteSqlRaw(@"
            CREATE OR ALTER VIEW vista_reporte_consolidacion AS
            SELECT
                cl.nombre AS Cliente,
                ca.nombre AS Afiliado,
                COUNT(p.nombre) AS Compras,
                r.nombre AS Conductor,
                SUM(p.monto_total) AS Monto_Total,
                SUM(p.monto_total) * 0.13 AS Monto_Servicio
            FROM [dbo].[Cliente] cl
            JOIN [dbo].[PedidosCliente] pc ON cl.cedula = pc.cedula_cliente
            JOIN [dbo].[Pedido] p ON pc.num_pedido = p.num_pedido
            JOIN [dbo].[Repartidor] r ON p.id_repartidor = r.id
            JOIN [dbo].[ComercioAfiliado] ca ON p.cedula_comercio = ca.cedula_juridica
            WHERE p.estado = 'Finalizado'
            GROUP BY cl.nombre, ca.nombre, r.nombre
        ");

        db.Database.ExecuteSqlRaw(@"
            CREATE OR ALTER VIEW vista_estadisticas_repartidores AS
            SELECT
                r.id AS ID_Repartidor,
                r.nombre + ' ' + r.apellido1 + ISNULL(' ' + r.apellido2, '') AS Nombre_Completo,
                r.usuario AS Usuario,
                r.correo AS Correo,
                dr.provincia AS Provincia,
                dr.canton AS Canton,
                dr.distrito AS Distrito,
                COUNT(DISTINCT p.num_pedido) AS Total_Entregas,
                COUNT(DISTINCT CASE WHEN p.estado = 'Finalizado' THEN p.num_pedido END) AS Entregas_Completadas,
                COUNT(DISTINCT CASE WHEN p.estado = 'En camino' THEN p.num_pedido END) AS Entregas_EnCurso,
                CAST(SUM(CASE WHEN p.estado = 'Finalizado' THEN p.monto_total ELSE 0 END) AS DECIMAL(10,2)) AS Dinero_Total_Movido,
                CAST(AVG(CAST(CASE WHEN p.estado = 'Finalizado' THEN p.monto_total ELSE NULL END AS FLOAT)) AS DECIMAL(10,2)) AS Monto_Promedio_Entrega,
                CAST(COUNT(tr.telefono) AS INT) AS Telefonos_Registrados,
                CAST(CASE WHEN COUNT(DISTINCT p.num_pedido) > 0
                    THEN (CAST(COUNT(DISTINCT CASE WHEN p.estado = 'Finalizado' THEN p.num_pedido END) AS FLOAT) /
                          CAST(COUNT(DISTINCT p.num_pedido) AS FLOAT)) * 100
                    ELSE 0 END AS DECIMAL(5,2)) AS Tasa_Exito_Porcentaje,
                CAST(CASE WHEN COUNT(DISTINCT CASE WHEN p.estado = 'En camino' THEN p.num_pedido END) > 0 THEN 0 ELSE 1 END AS BIT) AS Disponible_Actualmente,
                ISNULL(MAX(p.num_pedido), 0) AS Ultimo_Pedido_ID,
                CAST(MAX(CASE WHEN p.estado = 'Finalizado' THEN CONVERT(DATE, GETDATE()) END) AS DATE) AS Fecha_Ultima_Entrega_Exitosa
            FROM Repartidor r
            LEFT JOIN DireccionRepartidor dr ON r.id = dr.id_repartidor
            LEFT JOIN Pedido p ON r.id = p.id_repartidor
            LEFT JOIN TelefonoRepartidor tr ON r.id = tr.cedula_repartidor
            GROUP BY r.id, r.nombre, r.apellido1, r.apellido2, r.usuario, r.correo,
                     dr.provincia, dr.canton, dr.distrito
        ");

        db.Database.ExecuteSqlRaw(@"
            CREATE OR ALTER VIEW vista_admin_comercio AS
            SELECT a.cedula, a.nombre, a.apellido1, a.apellido2, a.usuario, a.password, a.correo
            FROM Administrador a
            JOIN ComercioAfiliado c ON a.cedula = c.cedula_admin
        ");

        Console.WriteLine("Migración de schema completada.");

        // Batch 6: seed data para tablas vacías
        SeedDatabase(db);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Advertencia en migración de schema: {ex.Message}");
    }
}

// Configuración del pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Configuración de CORS mejorada
#region Config. CORS
app.UseCors(options =>
{
    var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>()
        ?? new[] { "http://localhost:4200", "http://localhost:3000", "http://localhost:5000" };
    
    options
        .WithOrigins(allowedOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
});
#endregion

app.UseAuthorization();

app.MapControllers();

Console.WriteLine($"Environment: {Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}");

app.Run();

static void SeedDatabase(AdministradorContext db)
{
    // TipoComercio — explicit IDs porque la tabla puede no tener IDENTITY
    try {
        db.Database.ExecuteSqlRaw(@"
            SET IDENTITY_INSERT TipoComercio ON;
            IF (SELECT COUNT(*) FROM TipoComercio) = 0
            BEGIN
                INSERT INTO TipoComercio (id, nombre) VALUES
                (1,'Restaurante'),(2,'Supermercado'),(3,'Farmacia'),(4,'Cafetería'),
                (5,'Panadería'),(6,'Carnicería'),(7,'Heladería'),(8,'Librería'),
                (9,'Ferretería'),(10,'Zapatería'),(11,'Peluquería'),(12,'Gimnasio'),
                (13,'Óptica'),(14,'Veterinaria'),(15,'Lavandería'),(16,'Tintorería'),
                (17,'Pizzería'),(18,'Bar'),(19,'Vivero'),(20,'Pastelería'),
                (21,'Pescadería'),(22,'Joyería'),(23,'Florería'),(24,'Tienda de electrónica'),
                (25,'Tienda de ropa'),(26,'Tienda de deportes'),(27,'Centro de belleza'),
                (28,'Tienda de muebles'),(29,'Tienda de mascotas'),(30,'Tienda de música');
            END
            SET IDENTITY_INSERT TipoComercio OFF;
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed TipoComercio: {ex.Message}"); }

    try {
        db.Database.ExecuteSqlRaw(@"
            IF NOT EXISTS (SELECT 1 FROM Administrador WHERE cedula = 101)
                INSERT INTO Administrador (cedula, usuario, password, nombre, apellido1, apellido2, correo)
                VALUES (101,'admin_juan','Pass2024!','Juan','González','Vega','juan.gonzalez@ubytec.com');

            IF (SELECT COUNT(*) FROM Administrador) < 30
            BEGIN
                INSERT INTO Administrador (cedula, usuario, password, nombre, apellido1, apellido2) VALUES
                (102,'admin_maria','Segura123','María','García','López'),
                (103,'admin_carlos','Clave456','Carlos','Rodríguez','Martínez'),
                (104,'admin_ana','Acceso789','Ana','Sánchez','Vargas'),
                (105,'admin_jose','Secreto321','José','Fernández','Cruz'),
                (106,'admin_laura','Clave654','Laura','Jiménez','Herrera'),
                (107,'admin_pedro','Seguro987','Pedro','Mora','Ramírez'),
                (108,'admin_sofia','Acceso246','Sofía','Arias','Corrales'),
                (109,'admin_david','Clave135','David','Salas','Navarro'),
                (110,'admin_monica','Seguro357','Mónica','Álvarez','Castillo'),
                (111,'admin_antonio','Acceso468','Antonio','Ruiz','Chaves'),
                (112,'admin_diana','Clave579','Diana','Gutiérrez','Solano'),
                (113,'admin_manuel','Seguro246','Manuel','Méndez','Acosta'),
                (114,'admin_elena','Acceso135','Elena','Castro','Zamora'),
                (115,'admin_javier','Clave789','Javier','Blanco','Rojas'),
                (116,'admin_lucia','Seguro456','Lucía','Marín','Cortés'),
                (117,'admin_miguel','Acceso987','Miguel','Núñez','Montero'),
                (118,'admin_patricia','Clave246','Patricia','Solís','Brenes'),
                (119,'admin_rafael','Seguro135','Rafael','Trejos','Madriz'),
                (120,'admin_paula','Acceso579','Paula','Quesada','Araya'),
                (121,'admin_francisco','Clave357','Francisco','Hernández','Vindas'),
                (122,'admin_alejandra','Seguro468','Alejandra','Campos','Porras'),
                (123,'admin_oscar','Acceso654','Óscar','Vargas','Esquivel'),
                (124,'admin_isabel','Clave246x','Isabel','Murillo','Céspedes'),
                (125,'admin_julio','Seguro789','Julio','Rojas','Aguilar'),
                (126,'admin_karen','Acceso357','Karen','Mora','Sánchez'),
                (127,'admin_ernesto','Clave468','Ernesto','Castro','Jiménez'),
                (128,'admin_valeria','Seguro579','Valeria','Arias','Rodríguez'),
                (129,'admin_rodrigo','Acceso135x','Rodrigo','Fernández','Gómez'),
                (130,'admin_camila','Clave987','Camila','Navarro','López');
                -- Hashear passwords recién insertados
                UPDATE Administrador SET password = CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', password), 2) WHERE LEN(password) <> 64;
            END
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed Admins: {ex.Message}"); }

    try {
        db.Database.ExecuteSqlRaw(@"
            IF (SELECT COUNT(*) FROM Repartidor) = 0
            BEGIN
                INSERT INTO Repartidor (id, usuario, nombre, apellido1, apellido2, correo, password, disponible) VALUES
                (1,'rep_carlos','Carlos','Rodríguez','López','carlos@rep.com','Reparto2024!','Disponible'),
                (2,'rep_ana','Ana','Martínez','Cruz','ana@rep.com','Reparto2024!','Disponible'),
                (3,'rep_luis','Luis','Hernández','Gómez','luis@rep.com','Reparto2024!','Disponible'),
                (4,'rep_maria','María','Sánchez','Pérez','maria@rep.com','Reparto2024!','Disponible'),
                (5,'rep_jose','José','García','Ramírez','joseg@rep.com','Reparto2024!','Disponible'),
                (6,'rep_sofia','Sofía','Fernández','Vargas','sofia@rep.com','Reparto2024!','Disponible'),
                (7,'rep_david','David','Mora','Jiménez','david@rep.com','Reparto2024!','Disponible'),
                (8,'rep_laura','Laura','Castro','Navarro','laura@rep.com','Reparto2024!','Disponible'),
                (9,'rep_pablo','Pablo','Rojas','Acosta','pablo@rep.com','Reparto2024!','Disponible'),
                (10,'rep_elena','Elena','Alvarado','Solano','elena@rep.com','Reparto2024!','Disponible'),
                (11,'rep_juan','Juan','Arias','Chaves','juan@rep.com','Reparto2024!','Disponible'),
                (12,'rep_monica','Mónica','Méndez','Cortés','monica@rep.com','Reparto2024!','Disponible'),
                (13,'rep_francisco','Francisco','Blanco','Madriz','francisco@rep.com','Reparto2024!','Disponible'),
                (14,'rep_isabel','Isabel','Núñez','Trejos','isabel@rep.com','Reparto2024!','Disponible'),
                (15,'rep_manuel','Manuel','Quesada','Brenes','manuel@rep.com','Reparto2024!','Disponible'),
                (16,'rep_karen','Karen','Villalobos','Esquivel','karen@rep.com','Reparto2024!','Disponible'),
                (17,'rep_ernesto','Ernesto','Campos','Salas','ernesto@rep.com','Reparto2024!','Disponible'),
                (18,'rep_valeria','Valeria','Ramírez','Rodríguez','valeria@rep.com','Reparto2024!','Disponible');
                UPDATE Repartidor SET password = CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', password), 2) WHERE LEN(password) <> 64;
            END
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed Repartidor: {ex.Message}"); }

    try {
        db.Database.ExecuteSqlRaw(@"
            IF (SELECT COUNT(*) FROM Cliente) = 0
            BEGIN
                INSERT INTO Cliente (cedula, password, nombre, usuario, apellido1, apellido2, correo, fecha_nacimiento) VALUES
                (201,'Clave123!','Juan','juan_perez','Pérez','Gómez','juan.perez@email.com','1990-05-15'),
                (202,'Seguro456@','María','maria_garcia','García','López','maria.garcia@email.com','1985-11-22'),
                (203,'Acceso789#','Carlos','carlos_rod','Rodríguez','Martínez','carlos.rod@email.com','1988-03-10'),
                (204,'Password246$','Ana','ana_sanchez','Sánchez','Vargas','ana.sanchez@email.com','1992-07-18'),
                (205,'Clave579%','José','jose_fernandez','Fernández','Cruz','jose.fer@email.com','1975-09-05'),
                (206,'Seguro135^','Laura','laura_jimenez','Jiménez','Herrera','laura.jim@email.com','1993-12-30'),
                (207,'Acceso468*','Pedro','pedro_mora','Mora','Ramírez','pedro.mora@email.com','1980-06-25'),
                (208,'Clave987!','Sofía','sofia_arias','Arias','Corrales','sofia.arias@email.com','1987-02-14'),
                (209,'Seguro246@','David','david_salas','Salas','Navarro','david.salas@email.com','1995-08-07'),
                (210,'Acceso135#','Mónica','monica_alv','Álvarez','Castillo','monica.alv@email.com','1983-04-19'),
                (211,'Clave357$','Antonio','antonio_ruiz','Ruiz','Chaves','antonio.ruiz@email.com','1990-11-11'),
                (212,'Seguro468%','Diana','diana_gut','Gutiérrez','Solano','diana.gut@email.com','1986-01-26'),
                (213,'Acceso579^','Manuel','manuel_men','Méndez','Acosta','manuel.men@email.com','1991-07-03'),
                (214,'Clave789*','Elena','elena_castro','Castro','Zamora','elena.cas@email.com','1984-10-16'),
                (215,'Seguro135!','Javier','javier_blan','Blanco','Rojas','javier.blan@email.com','1989-05-22'),
                (216,'Acceso246@','Lucía','lucia_marin','Marín','Cortés','lucia.mar@email.com','1993-03-08'),
                (217,'Clave357#','Miguel','miguel_nun','Núñez','Montero','miguel.nun@email.com','1982-12-01'),
                (218,'Seguro468$','Patricia','patricia_sol','Solís','Brenes','patricia.sol@email.com','1986-09-14');
                UPDATE Cliente SET password = CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', password), 2) WHERE LEN(password) <> 64;
            END
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed Cliente: {ex.Message}"); }

    try {
        db.Database.ExecuteSqlRaw(@"
            IF (SELECT COUNT(*) FROM ComercioAfiliado) = 0
            BEGIN
                INSERT INTO ComercioAfiliado (cedula_juridica, nombre, correo, SINPE, id_tipo, cedula_admin) VALUES
                ('3101234567','Restaurante El Buen Sabor','contacto@buensabor.com','8801234567',1,101),
                ('3107654321','Supermercado El Ahorro','info@ahorro.com','8807654321',2,102),
                ('3102345678','Farmacia Central','ventas@farmaciacentral.com','8802345678',3,103),
                ('3108765432','Cafetería Aroma','contacto@cafearoma.com','8808765432',4,104),
                ('3103456789','Panadería San José','pedidos@panaderia.com','8803456789',5,105),
                ('3109876543','Carnicería Don Pepe','contacto@carniceria.com','8809876543',6,106),
                ('3104567890','Heladería Tropical','ventas@heladeria.com','8804567890',7,107),
                ('3110987654','Librería Cultura','info@libreria.com','8810987654',8,108),
                ('3105678901','Ferretería El Constructor','contacto@ferreteria.com','8805678901',9,109),
                ('3111234561','Zapatería Confort','ventas@zapateria.com','8811234561',10,110),
                ('3106789012','Peluquería Elegance','citas@peluqueria.com','8806789012',11,111),
                ('3112345671','Gimnasio Power','info@gimnasio.com','8812345671',12,112),
                ('3107890123','Óptica Visión','contacto@optica.com','8807890123',13,113),
                ('3113456781','Veterinaria San Canino','atencion@veterinaria.com','8813456781',14,114),
                ('3108901234','Lavandería Express','servicio@lavanderia.com','8808901234',15,115),
                ('3114567891','Tintorería Limpieza Total','contacto@tintoreria.com','8814567891',16,116),
                ('3109012345','Pizzería Italia','pedidos@pizzeria.com','8809012345',17,117),
                ('3115678902','Bar El Rincón','reservas@bar.com','8815678902',18,118);
            END
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed ComercioAfiliado: {ex.Message}"); }

    try {
        db.Database.ExecuteSqlRaw(@"
            SET IDENTITY_INSERT Producto ON;
            IF (SELECT COUNT(*) FROM Producto) = 0
            BEGIN
                INSERT INTO Producto (id, nombre, categoria, precio) VALUES
                (1,'Pizza Familiar','Comida Rápida',12.50),(2,'Arroz 1kg','Granos',1.25),
                (3,'Paracetamol 500mg','Medicamentos',0.75),(4,'Café Molido 250g','Bebidas',4.50),
                (5,'Pan Integral','Panadería',2.00),(6,'Pollo Entero','Carnes',8.75),
                (7,'Helado de Chocolate','Postres',3.25),(8,'Libro de Cocina','Libros',15.99),
                (9,'Martillo','Herramientas',6.50),(10,'Zapatos Deportivos','Calzado',45.00),
                (11,'Corte de Cabello','Servicios de Belleza',10.00),(12,'Membresía Gimnasio','Servicios',35.00),
                (13,'Examen de Vista','Servicios de Salud',25.00),(14,'Vacuna para Perro','Servicios Veterinarios',20.00),
                (15,'Lavado de Ropa','Servicios de Limpieza',8.50),(16,'Limpieza en Seco','Servicios de Limpieza',12.00),
                (17,'Pizza Mediana','Comida Rápida',8.75),(18,'Cerveza Artesanal','Bebidas Alcohólicas',3.50);
            END
            SET IDENTITY_INSERT Producto OFF;
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed Producto: {ex.Message}"); }

    try {
        db.Database.ExecuteSqlRaw(@"
            IF (SELECT COUNT(*) FROM DireccionRepartidor) = 0
            BEGIN
                INSERT INTO DireccionRepartidor (id_repartidor, provincia, canton, distrito) VALUES
                (1,'San José','Central','Carmen'),(2,'Alajuela','Atenas','Jesús'),
                (3,'Cartago','La Unión','San Rafael'),(4,'Heredia','Santo Domingo','Santa Rosa'),
                (5,'Guanacaste','Liberia','Cañas Dulces'),(6,'Puntarenas','Central','Barranca'),
                (7,'Limón','Central','Cieneguita'),(8,'San José','Escazú','San Rafael'),
                (9,'Alajuela','Upala','Bijagua'),(10,'Heredia','Belén','La Ribera'),
                (11,'San José','Goicoechea','San Francisco'),(12,'Alajuela','San Ramón','San Isidro'),
                (13,'Cartago','Turrialba','La Suiza'),(14,'Heredia','San Isidro','San José'),
                (15,'Guanacaste','Nicoya','San Antonio'),(16,'Puntarenas','Coto Brus','Rivas'),
                (17,'Limón','Pococí','La Rita'),(18,'San José','Alajuelita','San Josecito');
            END
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed DireccionRepartidor: {ex.Message}"); }

    try {
        db.Database.ExecuteSqlRaw(@"
            IF (SELECT COUNT(*) FROM DireccionAdministrador) = 0
            BEGIN
                INSERT INTO DireccionAdministrador (id_admin, provincia, canton, distrito) VALUES
                (101,'San José','Central','Carmen'),(102,'San José','Alajuelita','San Antonio'),
                (103,'Alajuela','Central','San José'),(104,'Cartago','Central','Carmen'),
                (105,'Cartago','La Unión','San Rafael'),(106,'Heredia','Central','Mercedes'),
                (107,'Heredia','Santo Domingo','Santa Rosa'),(108,'Guanacaste','Liberia','Cañas Dulces'),
                (109,'Guanacaste','Nicoya','Sámara'),(110,'Puntarenas','Central','Barranca'),
                (111,'Puntarenas','Esparza','San Juan Grande'),(112,'Limón','Central','Cieneguita'),
                (113,'Limón','Guácimo','Río Jiménez'),(114,'San José','Escazú','San Rafael'),
                (115,'San José','Santa Ana','Uruca'),(116,'Alajuela','Atenas','Jesús'),
                (117,'Cartago','Paraíso','Orosi'),(118,'Heredia','Santo Domingo','Santa Rosa');
            END
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed DireccionAdministrador: {ex.Message}"); }

    try {
        db.Database.ExecuteSqlRaw(@"
            IF (SELECT COUNT(*) FROM DireccionComercio) = 0
            BEGIN
                INSERT INTO DireccionComercio (id_comercio, provincia, canton, distrito) VALUES
                ('3101234567','San José','Central','Carmen'),
                ('3107654321','San José','Desamparados','San Rafael Abajo'),
                ('3102345678','Alajuela','Central','San José'),
                ('3108765432','Alajuela','San Ramón','San Juan'),
                ('3103456789','Cartago','Central','Dulce Nombre'),
                ('3109876543','Cartago','Turrialba','Pavones'),
                ('3104567890','Heredia','Central','Mercedes'),
                ('3110987654','Heredia','San Isidro','San Isidro'),
                ('3105678901','Guanacaste','Liberia','Cañas Dulces'),
                ('3111234561','Guanacaste','Nicoya','Sámara'),
                ('3106789012','Puntarenas','Central','Barranca'),
                ('3112345671','Puntarenas','Esparza','San Juan Grande'),
                ('3107890123','Limón','Central','Cieneguita'),
                ('3113456781','Limón','Guácimo','Río Jiménez'),
                ('3108901234','San José','Escazú','San Rafael'),
                ('3114567891','San José','Santa Ana','Uruca'),
                ('3109012345','Alajuela','Atenas','Jesús'),
                ('3115678902','Cartago','Paraíso','Orosi');
            END
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed DireccionComercio: {ex.Message}"); }

    try {
        db.Database.ExecuteSqlRaw(@"
            IF (SELECT COUNT(*) FROM DireccionCliente) = 0
            BEGIN
                INSERT INTO DireccionCliente (id_cliente, provincia, canton, distrito) VALUES
                (201,'San José','Central','Carmen'),(202,'Alajuela','Atenas','San José'),
                (203,'Cartago','Turrialba','La Suiza'),(204,'Heredia','San Isidro','San José'),
                (205,'Guanacaste','Liberia','Cañas Dulces'),(206,'Puntarenas','Central','Barranca'),
                (207,'Limón','Central','Cieneguita'),(208,'San José','Escazú','San Rafael'),
                (209,'Alajuela','San Ramón','San Isidro'),(210,'Heredia','Barva','San José'),
                (211,'San José','Goicoechea','San Francisco'),(212,'Alajuela','La Fortuna','Muelle'),
                (213,'Cartago','La Unión','San Rafael'),(214,'Heredia','Santo Domingo','Santa Rosa'),
                (215,'Guanacaste','Santa Cruz','Diriá'),(216,'Puntarenas','Coto Brus','Rivas'),
                (217,'Limón','Pococí','La Rita'),(218,'San José','Alajuelita','San Josecito');
            END
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed DireccionCliente: {ex.Message}"); }

    try {
        db.Database.ExecuteSqlRaw(@"
            SET IDENTITY_INSERT Pedido ON;
            IF (SELECT COUNT(*) FROM Pedido) = 0
            BEGIN
                INSERT INTO Pedido (num_pedido, nombre, estado, monto_total, id_repartidor, cedula_comercio) VALUES
                (1,'Pedido Juan - Pizza','Finalizado',35.50,1,'3101234567'),
                (2,'Pedido María - Supermercado','Finalizado',45.75,2,'3107654321'),
                (3,'Pedido Carlos - Medicamentos','Finalizado',22.50,3,'3102345678'),
                (4,'Pedido Ana - Desayuno','Finalizado',15.25,4,'3108765432'),
                (5,'Pedido José - Panadería','Finalizado',28.00,5,'3103456789'),
                (6,'Pedido Laura - Carnicería','Finalizado',18.75,6,'3109876543'),
                (7,'Pedido Pedro - Heladería','Finalizado',55.50,7,'3104567890'),
                (8,'Pedido Sofía - Librería','Finalizado',42.25,8,'3110987654'),
                (9,'Pedido David - Ferretería','Finalizado',89.99,9,'3105678901'),
                (10,'Pedido Mónica - Zapatería','Finalizado',25.00,10,'3111234561'),
                (11,'Pedido Antonio - Peluquería','Finalizado',35.00,11,'3106789012'),
                (12,'Pedido Diana - Gimnasio','Finalizado',50.00,12,'3112345671'),
                (13,'Pedido Manuel - Óptica','Finalizado',40.00,13,'3107890123'),
                (14,'Pedido Elena - Veterinaria','Finalizado',17.00,14,'3113456781'),
                (15,'Pedido Javier - Lavandería','Finalizado',24.00,15,'3108901234'),
                (16,'Pedido Lucía - Tintorería','En camino',32.25,16,'3114567891'),
                (17,'Pedido Miguel - Pizzería','En camino',30.00,17,'3109012345'),
                (18,'Pedido Patricia - Bar','Preparado',45.00,18,'3115678902');
            END
            SET IDENTITY_INSERT Pedido OFF;
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed Pedido: {ex.Message}"); }

    try {
        db.Database.ExecuteSqlRaw(@"
            IF (SELECT COUNT(*) FROM PedidosCliente) = 0
            BEGIN
                INSERT INTO PedidosCliente (num_pedido, cedula_cliente) VALUES
                (1,201),(2,202),(3,203),(4,204),(5,205),(6,206),
                (7,207),(8,208),(9,209),(10,210),(11,211),(12,212),
                (13,213),(14,214),(15,215),(16,216),(17,217),(18,218);
            END
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed PedidosCliente: {ex.Message}"); }

    try {
        db.Database.ExecuteSqlRaw(@"
            IF (SELECT COUNT(*) FROM ProductosPedidos) = 0
            BEGIN
                INSERT INTO ProductosPedidos (num_pedido, id_producto) VALUES
                (1,1),(1,17),(2,2),(2,4),(3,3),(4,5),(4,4),(5,5),
                (6,6),(7,7),(8,8),(9,9),(10,10),(11,11),(12,12),
                (13,13),(14,14),(15,15),(16,16),(17,17),(18,18);
            END
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed ProductosPedidos: {ex.Message}"); }

    try {
        db.Database.ExecuteSqlRaw(@"
            IF (SELECT COUNT(*) FROM DireccionPedido) = 0
            BEGIN
                INSERT INTO DireccionPedido (id_pedido, provincia, canton, distrito) VALUES
                (1,'San José','Central','Carmen'),(2,'Alajuela','Atenas','Jesús'),
                (3,'Cartago','La Unión','San Rafael'),(4,'Heredia','Santo Domingo','Santa Rosa'),
                (5,'Guanacaste','Liberia','Cañas Dulces'),(6,'Puntarenas','Central','Barranca'),
                (7,'Limón','Central','Cieneguita'),(8,'San José','Escazú','San Rafael'),
                (9,'Alajuela','Upala','Bijagua'),(10,'Heredia','Belén','La Ribera'),
                (11,'Puntarenas','Esparza','San Juan Grande'),(12,'Cartago','Paraíso','Orosi'),
                (13,'San José','Puriscal','Candelarita'),(14,'San José','Moravia','San Vicente'),
                (15,'Guanacaste','Santa Cruz','Tamarindo'),(16,'Heredia','Santo Domingo','Santa Rosa'),
                (17,'Puntarenas','Corredores','La Cuesta'),(18,'Alajuela','San Ramón','San Juan');
            END
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed DireccionPedido: {ex.Message}"); }

    try {
        db.Database.ExecuteSqlRaw(@"
            IF (SELECT COUNT(*) FROM ValidacionComercio) = 0
            BEGIN
                INSERT INTO ValidacionComercio (cedula_comercio, cedula_admin, estado) VALUES
                ('3101234567',101,'Aprobado'),('3107654321',102,'Pendiente'),
                ('3102345678',103,'Rechazado'),('3108765432',104,'Aprobado'),
                ('3103456789',105,'Pendiente'),('3109876543',106,'Aprobado'),
                ('3104567890',107,'Rechazado'),('3110987654',108,'Aprobado'),
                ('3105678901',109,'Pendiente'),('3111234561',110,'Aprobado'),
                ('3106789012',111,'Rechazado'),('3112345671',112,'Pendiente'),
                ('3107890123',113,'Aprobado'),('3113456781',114,'Rechazado'),
                ('3108901234',115,'Pendiente'),('3114567891',116,'Aprobado'),
                ('3109012345',117,'Rechazado'),('3115678902',118,'Aprobado');
            END
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed ValidacionComercio: {ex.Message}"); }

    try {
        db.Database.ExecuteSqlRaw(@"
            IF (SELECT COUNT(*) FROM ProductosComercio) = 0
            BEGIN
                INSERT INTO ProductosComercio (cedula_comercio, id_producto) VALUES
                ('3101234567',1),('3101234567',17),('3107654321',2),('3107654321',4),
                ('3102345678',3),('3108765432',4),('3108765432',5),('3103456789',5),
                ('3109876543',6),('3104567890',7),('3110987654',8),('3105678901',9),
                ('3111234561',10),('3106789012',11),('3112345671',12),('3107890123',13),
                ('3113456781',14),('3108901234',15),('3114567891',16),('3109012345',17),
                ('3115678902',18);
            END
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed ProductosComercio: {ex.Message}"); }

    try {
        db.Database.ExecuteSqlRaw(@"
            IF (SELECT COUNT(*) FROM TelefonoAdmin) = 0
            BEGIN
                INSERT INTO TelefonoAdmin (cedula_admin, telefono) VALUES
                (101,'88801001'),(101,'88801002'),(102,'88802001'),(103,'88803001'),
                (104,'88804001'),(105,'88805001'),(106,'88806001'),(107,'88807001'),
                (108,'88808001'),(109,'88809001'),(110,'88810001'),(111,'88811001'),
                (112,'88812001'),(113,'88813001'),(114,'88814001'),(115,'88815001'),
                (116,'88816001'),(117,'88817001'),(118,'88818001');
            END
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed TelefonoAdmin: {ex.Message}"); }

    try {
        db.Database.ExecuteSqlRaw(@"
            IF (SELECT COUNT(*) FROM TelefonoRepartidor) = 0
            BEGIN
                INSERT INTO TelefonoRepartidor (cedula_repartidor, telefono) VALUES
                (1,'88901001'),(2,'88902001'),(3,'88903001'),(4,'88904001'),
                (5,'88905001'),(6,'88906001'),(7,'88907001'),(8,'88908001'),
                (9,'88909001'),(10,'88910001'),(11,'88911001'),(12,'88912001'),
                (13,'88913001'),(14,'88914001'),(15,'88915001'),(16,'88916001'),
                (17,'88917001'),(18,'88918001');
            END
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed TelefonoRepartidor: {ex.Message}"); }

    try {
        db.Database.ExecuteSqlRaw(@"
            IF (SELECT COUNT(*) FROM TelefonoCliente) = 0
            BEGIN
                INSERT INTO TelefonoCliente (cedula_cliente, telefono) VALUES
                (201,'86501001'),(202,'86502001'),(203,'86503001'),(204,'86504001'),
                (205,'86505001'),(206,'86506001'),(207,'86507001'),(208,'86508001'),
                (209,'86509001'),(210,'86510001'),(211,'86511001'),(212,'86512001'),
                (213,'86513001'),(214,'86514001'),(215,'86515001'),(216,'86516001'),
                (217,'86517001'),(218,'86518001');
            END
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed TelefonoCliente: {ex.Message}"); }

    try {
        db.Database.ExecuteSqlRaw(@"
            IF (SELECT COUNT(*) FROM TarjetaCredito) = 0
            BEGIN
                INSERT INTO TarjetaCredito (numero_tarjeta, cedula_cliente, fecha_vencimiento, cvv) VALUES
                (1234567890123456,201,'2026-12-31',123),(2345678901234567,202,'2026-11-30',456),
                (3456789012345678,203,'2027-01-15',789),(4567890123456789,204,'2026-07-20',234),
                (5678901234567890,205,'2026-09-18',567),(6789012345678901,206,'2027-02-10',890),
                (7890123456789012,207,'2026-03-30',345),(8901234567890123,208,'2026-05-25',678),
                (9012345678901234,209,'2027-06-15',901),(1122334455667788,210,'2026-08-05',112),
                (2233445566778899,211,'2026-10-22',334),(3344556677889900,212,'2027-04-30',556),
                (4455667788990011,213,'2026-12-01',778),(5566778899001122,214,'2026-02-11',990),
                (6677889900112233,215,'2027-03-25',113),(7788990011223344,216,'2026-06-18',335),
                (8899001122334455,217,'2026-08-09',557),(9900112233445566,218,'2027-09-12',779);
            END
        ");
    } catch (Exception ex) { Console.WriteLine($"Seed TarjetaCredito: {ex.Message}"); }

    Console.WriteLine("Seed data completado.");
}
