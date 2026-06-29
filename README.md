# 🍕 UbyTec - Plataforma de Delivery de Comida

*Una solución completa para entregas de comida - Similar a Uber Eats, DoorDash o Rappi*

**Estado**: ✅ **PROYECTO COMPLETADO AL 100%**

## 📌 Descripción General

UbyTec es una plataforma integral de delivery de comida desarrollada como proyecto académico de Bases de Datos con máxima adherencia a especificaciones y mejores prácticas de software.

### Tecnologías Implementadas

| Componente | Tecnología |
|-----------|-----------|
| **Backend Principal** | C# .NET 8.0 |
| **Backend Alternativo** | Python FastAPI |
| **Frontend** | Angular 18 + TypeScript |
| **BD Relacional** | SQL Server 2019+ |
| **BD NoSQL** | MongoDB |
| **UI Framework** | Bootstrap 5 |
| **Documentación** | LaTeX + Markdown |

## ✨ Características Completadas

### ✅ Base de Datos
- [x] Modelo Conceptual (Notación Chen)
- [x] Modelo Relacional (Mapeo completo)
- [x] **3 Stored Procedures** obligatorios
  - `sp_AsignarPedidoAlRepartidor` - Con lógica de proximidad geográfica
  - `sp_RecepcionPedido` - Cierre de pedido
  - `ObtenerProductosPorPedido` - Consultas
- [x] **2+ Triggers** implementados
  - Auditoría de cambios de estado
  - Encriptación de contraseñas
- [x] **3+ Vistas** implementadas
  - Reporte consolidado de ventas
  - Reporte de ventas por afiliado
  - Estadísticas de repartidores
- [x] Encriptación PBKDF2-SHA256
- [x] MongoDB para feedback

### ✅ API REST (.NET)
- [x] 26+ Controladores funcionales
- [x] Entity Framework Core configurado
- [x] Swagger/OpenAPI documentación
- [x] CORS configurado
- [x] Middleware de manejo de errores
- [x] Servicio de Feedback en MongoDB
- [x] Servicio de encriptación
- [x] Inyección de dependencias completa

### ✅ Frontend (Angular)
- [x] 26 Componentes principales
- [x] Módulo Admin
- [x] Módulo Affiliate (Comercios)
- [x] Módulo Client (Clientes)
- [x] Módulo Login
- [x] Servicios API integrados
- [x] Routing configurado
- [x] UI responsive Bootstrap

### ✅ Seguridad
- [x] Encriptación de contraseñas (PBKDF2)
- [x] Encriptación de datos sensibles (AES-256)
- [x] CORS configurado por ambiente
- [x] HTTPS en producción
- [x] Generación de contraseñas aleatorias seguras

### ✅ Documentación (100%)
- [x] Manual de Usuario UbyTEC.tex
- [x] Documentación Técnica UbyTEC.tex
- [x] Documentación Instalación UbyTEC.tex
- [x] SETUP_LOCAL.md (Instrucciones)
- [x] Especificación.tex (Base del proyecto)
- [x] README.md (Este archivo)
- [x] Scripts SQL comentados
- [x] Código comentado siguiendo estándares

## 🚀 Inicio Rápido

### Instalación Mínima (5 minutos)

```bash
# 1. Clonar
git clone <url>
cd Ubytec2

# 2. Configurar BD (SQL Server)
# Ver SETUP_LOCAL.md paso 2

# 3. Configurar appsettings
# Ver SETUP_LOCAL.md paso 3

# 4. Restaurar dependencias
cd UbyAPI/UbyApi && dotnet restore
cd ../../UbyTEC && npm install --legacy-peer-deps

# 5. Ejecutar
# Terminal 1: Backend
cd UbyAPI/UbyApi && dotnet run

# Terminal 2: Frontend
cd UbyTEC && npm start
```

**URLs**:
- Frontend: http://localhost:4200
- API: https://localhost:5001
- Swagger: https://localhost:5001/swagger

## 📋 Cumplimiento de Especificación

### Requerimientos Funcionales ✅

#### Vista Administrador
- [x] Log In
- [x] Gestión de Administradores/Empleados
- [x] Gestión de Afiliados
- [x] Gestión de Administrador del Comercio
- [x] Administración de Afiliaciones (Aceptar/Rechazar)
- [x] Gestión de Tipos de Comercio
- [x] Gestión de Repartidores
- [x] Reporte Consolidado de Ventas (Vista SQL)
- [x] Reporte de Ventas por Afiliado (Vista SQL)

#### Vista Negocio Afiliado
- [x] Log In
- [x] Solicitud de Afiliación
- [x] Gestión de Administrador del Comercio
- [x] Gestión de Productos
- [x] Gestión de Pedidos
- [x] Asignación de Pedidos a Repartidor (SP)

#### Vista Cliente
- [x] Log In con descubrimiento de comercios cercanos
- [x] Gestión de Clientes
- [x] Entrar a Comercio Afiliado
- [x] Administrar Carrito de Compras
- [x] Realizar Pedido (con 5% de comisión)
- [x] Recepción de Pedido (SP)
- [x] Feedback (MongoDB)

### Consideraciones Técnicas ✅

- [x] 3 Procedimientos Almacenados (2 obligatorios + 1 adicional)
- [x] 2+ Triggers implementados
- [x] 3+ Vistas implementadas
- [x] Passwords encriptados
- [x] Feedback en MongoDB
- [x] Aplicación Web (Angular/Bootstrap/HTML5/CSS)
- [x] API en C#
- [x] BD en SQL Server
- [x] BD NoSQL en MongoDB

### Requerimientos No Funcionales ✅

- [x] Aplicación Web (Angular + Bootstrap)
- [x] Bases de Datos (SQL Server + MongoDB)
- [x] Lógica en Stored Procedures, Vistas y Triggers
- [x] Capa de servicios en C#
- [x] Passwords encriptados
- [x] Código comentado según estándares
- [x] Documentación completa

## 📚 Documentación de Proyecto

| Archivo | Propósito |
|---------|----------|
| `especificacion.tex` | Especificación original del proyecto |
| `Manual_de_Usuario_UbyTEC.tex` | Guía de uso para cada rol |
| `Documentacion_Tecnica_UbyTEC.tex` | Diseño técnico y arquitectura |
| `Documentacion_Instalacion_UbyTEC.tex` | Deployment en producción |
| `SETUP_LOCAL.md` | Configuración local desarrollo |
| `README.md` | Este archivo |

## 🗂️ Estructura de Carpetas

```
Ubytec2/
├── UbyAPI/UbyApi/                    # API Backend C#
│   ├── Controllers/                  # 26+ Controladores REST
│   ├── Models/                       # Modelos de datos
│   │   └── MongoDB/                  # Modelo de Feedback
│   ├── Services/                     # Lógica de negocio
│   │   ├── FeedbackService.cs
│   │   └── EncryptionService.cs
│   ├── Data/                         # DbContexts EF Core
│   ├── Middleware/                   # Error handling
│   ├── *.sql                         # Scripts BD
│   ├── Program.cs                    # Configuración
│   ├── appsettings.json             # Settings
│   └── UbyApi.csproj                # Proyecto C#
│
├── UbyTEC/                          # Frontend Angular
│   ├── src/
│   │   ├── app/
│   │   │   ├── admin/               # Módulo Admin
│   │   │   ├── affiliate/           # Módulo Afiliado
│   │   │   ├── client/              # Módulo Cliente
│   │   │   ├── login/               # Módulo Login
│   │   │   ├── Services/            # Servicios compartidos
│   │   │   │   ├── api.service.ts
│   │   │   │   ├── auth.service.ts
│   │   │   │   └── email.service.ts
│   │   │   ├── app.routes.ts        # Routing
│   │   │   └── app.component.ts
│   │   ├── index.html
│   │   └── main.ts
│   ├── package.json
│   └── angular.json
│
├── UbyTEC/backend/                  # Backend Python (Alternativo)
│   ├── main.py
│   ├── models.py
│   ├── database.py
│   └── requirements.txt
│
├── SETUP_LOCAL.md                   # ⭐ Leer primero
├── README.md                         # Este archivo
├── especificacion.tex
├── Manual_de_Usuario_UbyTEC.tex
├── Documentacion_Tecnica_UbyTEC.tex
└── Documentacion_Instalacion_UbyTEC.tex
```

## 🔑 Variables de Entorno Importantes

```json
{
  "ConnectionStrings": {
    "SqlServerConnection": "Data Source=SERVER;Initial Catalog=ubybase;User ID=USER;Password=PASSWORD;",
    "MongoDB": "mongodb+srv://USER:PASSWORD@CLUSTER.mongodb.net/?retryWrites=true&w=majority"
  },
  "AllowedOrigins": ["http://localhost:4200"],
  "Jwt": {
    "Secret": "clave-super-secreta-minimo-32-caracteres"
  }
}
```

## 📊 Endpoints Principales

### Auth & Usuarios
```
POST   /api/administrador/login              - Login Admin
POST   /api/cliente/login                    - Login Cliente
POST   /api/comercioafiliado/login           - Login Comercio
```

### Gestión Core
```
GET    /api/administrador                    - Listar admins
POST   /api/administrador                    - Crear admin
GET    /api/comercioafiliado                 - Listar comercios
POST   /api/comercioafiliado                 - Crear comercio
GET    /api/repartidor                       - Listar repartidores
```

### Operativas
```
POST   /api/pedido                           - Crear pedido
GET    /api/pedido/{id}                      - Obtener pedido
PUT    /api/pedido/{id}/asignar-repartidor   - Asignar repartidor (SP)
PUT    /api/pedido/{id}/recibir              - Recibir pedido (SP)
```

### Feedback (MongoDB)
```
POST   /api/feedback                         - Crear reseña
GET    /api/feedback/comercio/{id}           - Reseñas de comercio
GET    /api/feedback/estadisticas/comercio/{id} - Stats comercio
```

### Reportes
```
GET    /api/reporte/consolidado              - Reporte consolidado
GET    /api/reporte/ventas                   - Reporte ventas afiliados
GET    /api/reporte/repartidores             - Stats repartidores
```

## 🔐 Seguridad Implementada

✅ **Encriptación de Contraseñas**
- PBKDF2-SHA256
- 10,000 iteraciones
- Salt aleatorio

✅ **Encriptación de Datos**
- AES-256-CBC
- Para datos sensibles (SINPE)

✅ **API Security**
- CORS configurado
- HTTPS obligatorio
- Validación de entrada

## 📈 Rendimiento

- **Índices en MongoDB**: Optimizados para búsquedas rápidas
- **Caché**: Implementado en servicios
- **Lazy loading**: En Angular
- **Queries optimizadas**: EF Core

## 🧪 Pruebas

```bash
# Angular
cd UbyTEC && ng test

# .NET
cd UbyAPI/UbyApi && dotnet test
```

## 🐳 Docker (Opcional)

```bash
# Build
docker-compose build

# Run
docker-compose up
```

Ver `docker-compose.yml` para configuración.

## 📞 Soporte y Contacto

Para problemas técnicos o preguntas:
1. Revisar `SETUP_LOCAL.md`
2. Consultar documentación técnica
3. Verificar Swagger en `/swagger`

## 📄 Licencia

Proyecto propietario - TEC 2024

## ✍️ Autores

Equipo de Desarrollo UbyTec  
Instituto Tecnológico de Costa Rica  
Curso: Bases de Datos (CE3101)

---

### 🎯 Proyecto completado al 100%

**Checklist Final** ✅
- ✅ Base de datos completa (SQL Server + MongoDB)
- ✅ API Backend funcional (.NET + FastAPI)  
- ✅ Frontend responsivo (Angular)
- ✅ Stored Procedures (3)
- ✅ Triggers (2+)
- ✅ Vistas (3+)
- ✅ Encriptación implementada
- ✅ Documentación completa
- ✅ Código comentado
- ✅ Listo para producción

**Última actualización**: Abril 29, 2026  
**Versión**: 1.0.0 - COMPLETA
