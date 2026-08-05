# --- Etapa de compilación (Angular) ---
FROM node:20-alpine AS build
WORKDIR /app

COPY package.json package-lock.json ./
RUN npm ci

COPY . .
# ng build usa por defecto la configuración de producción (environment.prod.ts).
RUN npm run build

# --- Etapa de ejecución (Nginx sirve la SPA estática) ---
FROM nginx:1.27-alpine AS runtime
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist/sakai-ng /usr/share/nginx/html

EXPOSE 80
