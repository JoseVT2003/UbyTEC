# Build stage - Construcción del proyecto Angular
FROM node:20 AS build

# Configura el directorio de trabajo
WORKDIR /app

# Copia los archivos de configuración de npm
COPY package*.json ./

# Instala las dependencias
RUN npm install --legacy-peer-deps

# Copia los archivos del proyecto
COPY . .

# Construye el proyecto de Angular en modo producción
RUN npm run build -- --configuration production

# Runtime stage - Servir con Nginx
FROM nginx:alpine

# Copia la configuración de Nginx
COPY nginx.conf /etc/nginx/nginx.conf

# Copia los archivos compilados del build stage
COPY --from=build /app/dist/uby-tec /usr/share/nginx/html

# Expone el puerto
EXPOSE 80

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=10s --retries=3 \
    CMD wget --quiet --tries=1 --spider http://localhost/ || exit 1

# Comando para iniciar Nginx
CMD ["nginx", "-g", "daemon off;"]

# Copia los archivos construidos de Angular desde la etapa de construcción
COPY --from=build /app/dist/uby-tec/browser /usr/share/nginx/html

# Expone el puerto 80 para acceder a la aplicación
EXPOSE 80