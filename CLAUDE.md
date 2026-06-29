# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

UbyTEC is a food delivery platform with three user roles: **Admin**, **Afiliado** (commerce owner), and **Cliente** (customer). The primary stack is a C# .NET 8 API backed by SQL Server, with an Angular 18 SPA frontend. MongoDB stores only feedback. A Python FastAPI alternative backend (`UbyTEC/backend/`) exists but is not the primary API.

---

## Commands

### Backend (.NET 8)
```bash
cd UbyAPI/UbyApi
dotnet restore
dotnet run          # starts on http://localhost:5037
# Swagger UI: http://localhost:5037/swagger
```

### Frontend (Angular 18)
```bash
cd UbyTEC
npm install --legacy-peer-deps   # required due to peer dep conflicts
npm start           # http://localhost:4200
npm run build
```

### Python backend (alternate, not primary)
```bash
cd UbyTEC/backend
pip install -r requirements.txt
uvicorn main:app --reload
```

### Docker (full stack)
```bash
docker-compose up   # SQL Server on 1433, MongoDB on 27017, API on 5001, Angular on 4200
```

### Database setup (manual)
Run SQL scripts in order against SQL Server:
1. `UbyAPI/UbyApi/TablasUBY.sql` — schema and triggers
2. `UbyAPI/UbyApi/poblacion-tablas-uby.sql` — seed data

---

## Backend Architecture

### Pattern: one DbContext per entity, no service layer
Every database entity follows the pattern:
- `Models/*Item.cs` — EF Core entity (data annotations for validation and length)
- `Models/*Context.cs` — `DbContext` subclass with a single `DbSet<T>`; `OnModelCreating` maps to the table and declares triggers so EF tracks them correctly
- `Controllers/*Controller.cs` — `[ApiController]` that injects the context directly, no service layer between controller and DB

All ~25 contexts are individually registered in `Program.cs` sharing the single `SqlServerConnection` string.

### Dual controller variants
Some entities have two controllers:
- `*Controller.cs` — standard EF Core CRUD
- `*ControllerSQL.cs` — raw SQL / stored procedure calls for complex operations (e.g., `PedidosClienteControllerSQL`, `ValidacionComercioControllerSQL`)

### Security
- Passwords: PBKDF2-SHA256 via `EncryptionService.EncriptarPassword()` — stored format is `iterations:salt:hash`
- SINPE numbers: AES-256-CBC via `EncryptionService.EncriptarDatos()`
- SQL triggers (`trig_contraseña`, `Trigger_repartidor_contra`, `trig_contra_admi`) auto-encrypt passwords on insert/update at the DB level

### MongoDB (feedback only)
`FeedbackService` connects directly using the `MongoDB` connection string (not `Uby_Table`). The collection is `Feedback` in database `UbyTec`. Indexed on `NumPedido`, `CedulaCliente`, `CedulaComercio`.

### Key stored procedures
- `sp_AsignarPedidoAlRepartidor(@num_pedido, @cedula_comercio)` — assigns the geographically nearest available repartidor (same district > canton > province priority); sets pedido state to `"En camino"`
- `sp_RecepcionPedido` — closes out an order on delivery

### Views used in controllers
- `vista_admin_comercio` — admins linked to their commerce
- `view_reporte_consolidacion` — sales consolidation report
- `vista_estadisticas_repartidores` — repartidor stats report
- `vista_reporte_ventas` — per-affiliate sales report

### Connection strings (`appsettings.json`)
- `SqlServerConnection`: `Data Source=localhost,1433;Initial Catalog=ubybase;User ID=sa;Password=TU_PASSWORD;...`
- `MongoDB`: Atlas URI (also used in `Uby_Table` section for the legacy collection config)

---

## Frontend Architecture

### Module structure (role-based)
```
src/app/
  login/               — single login page, routes to role-specific header
  admin/               — Admin role
    pages/             — gestionar-{administradores,afiliados,afiliaciones,repartidores,tiposcomercio}, reportes-*
    services/          — ServicioAdminAPI, ServicioAfiliadoAPI, ServicioRepartidorAPI, ServicioTipoComercio
    interfaces/        — typed DTOs per entity (adminapp/, comercioafiliado/, repartidos/, tipocomercio/)
  affiliate/           — Afiliado (commerce) role
    pages/             — solicitud-afiliacion, gestion-{productos,pedidos,administrador}, edicion-administrador, recibo
  client/              — Cliente role
    pages/             — gestion-clientes, entrar-comercio, administrar-carrito, realizar-pedido, recepcion-pedido, feedback, ultimas-compras
    services/          — ClienteAPI/cliente.service.ts
    interfaces/        — allinterfaces.ts (all domain interfaces in one file)
  Services/            — shared
    API/api.service.ts — generic wrapper: getData/postData/putData/deleteData
    auth/auth.service.ts — session management
```

### API base URL
Hardcoded to `http://localhost:5037/api` in `api.service.ts` and `auth.service.ts`. Role-specific services also hardcode individual endpoint URLs.

### Authentication / Session storage
No JWT middleware is wired up on the backend. Login calls `GET /api/Administrador/{password}/{usuario}` (credentials in the URL). Session state is split across `localStorage` (client login: `loggedInUser`, `userType`) and `sessionStorage` (admin/negocio: `currentUser`, `userType`, `currentBusiness`). There are no route guards.

### Interface consolidation
All client-side domain interfaces live in `client/interfaces/allinterfaces.ts`. Admin-specific interfaces are split by role folder under `admin/interfaces/`.

### Routing
All routes are flat in `app.routes.ts`; no lazy loading, no guards. The `""` path renders `LoginComponent`.
