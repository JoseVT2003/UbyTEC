# Comandos para correr UbyTEC

## Requisitos previos
- Docker (instalado via Snap)
- .NET 8 SDK en `~/.dotnet/dotnet`
- Node.js / npm

---

## Levantar el stack

Abrir **3 terminales** y ejecutar en orden:

### Terminal 1 — Bases de datos
```bash
sudo docker compose -f ~/ProyectosEntrevistas/Ubytec2/docker-compose.yml start
```
> La primera vez usar `up` en lugar de `start`:
> ```bash
> sudo docker compose -f ~/ProyectosEntrevistas/Ubytec2/docker-compose.yml up sqlserver mongodb -d
> ```

### Terminal 2 — API (.NET)
Esperar ~15 segundos después de levantar las bases de datos, luego:
```bash
cd ~/ProyectosEntrevistas/Ubytec2/UbyAPI/UbyApi && ~/.dotnet/dotnet run
```
La API arranca en **http://localhost:5037**  
Swagger disponible en **http://localhost:5037/swagger**

> Al iniciar, el API crea automáticamente la base de datos `ubybase`, todas las tablas,
> los stored procedures, las vistas y los datos de prueba si no existen.

### Terminal 3 — Frontend (Angular)
```bash
cd ~/ProyectosEntrevistas/Ubytec2/UbyTEC && npm start
```
Frontend disponible en **http://localhost:4200**

---

## Apagar el stack

```bash
# Mata el frontend y la API
fuser -k 4200/tcp 5037/tcp

# Pausa los contenedores (conserva los datos)
sudo docker compose -f ~/ProyectosEntrevistas/Ubytec2/docker-compose.yml stop
```

---

## Credenciales de prueba

| Rol        | Usuario         | Contraseña    |
|------------|-----------------|---------------|
| Admin      | `admin_juan`    | `Pass2024!`   |
| Repartidor | `rep_carlos`    | `Reparto2024!`|
| Cliente    | `juan_perez`    | `Clave123!`   |

---

## Solución de problemas

**Puerto 1433 ya en uso al levantar SQL Server:**
```bash
sudo docker ps -a                          # identificar el contenedor viejo
sudo docker stop <nombre-contenedor-viejo>
sudo docker compose -f ~/ProyectosEntrevistas/Ubytec2/docker-compose.yml up sqlserver -d
```

**Puerto 5037 o 4200 ya en uso:**
```bash
fuser -k 5037/tcp   # mata lo que esté en el puerto de la API
fuser -k 4200/tcp   # mata lo que esté en el puerto del frontend
```

**Docker: permission denied:**
```bash
sudo groupadd docker          # si el grupo no existe
sudo usermod -aG docker $USER
newgrp docker
```
Si sigue fallando, usar `sudo` al correr docker compose.

**El API no conecta a SQL Server al arrancar:**  
SQL Server tarda ~15-20 segundos en estar listo. El API imprime una advertencia pero
sigue corriendo. Los stored procs, vistas y seed data se aplican en el siguiente reinicio
del API una vez que SQL Server esté disponible.
