# Despliegue del Backend en Railway

Railway permite desplegar aplicaciones ASP.NET Core desde GitHub usando Dockerfile. El backend ya esta preparado para leer el puerto `PORT` y la conexion PostgreSQL `DATABASE_URL`.

## 1. Crear proyecto

1. Entrar a Railway.
2. Crear un nuevo proyecto.
3. Agregar un servicio **PostgreSQL**.
4. Agregar un servicio desde GitHub usando el repositorio del backend.

## 2. Configuracion del backend

Railway detecta el `Dockerfile` del backend. Si te pide configuracion manual:

```text
Builder: Dockerfile
Dockerfile Path: Dockerfile
Healthcheck Path: /health
```

## 3. Variables del backend

En el servicio del backend, agregar estas variables:

```text
ASPNETCORE_ENVIRONMENT=Production
DATABASE_URL=${{Postgres.DATABASE_URL}}
Jwt__Key=<clave-larga-segura>
Jwt__Issuer=Control
Jwt__Audience=Control.Front
AdminSeed__Nombre=Administrador
AdminSeed__Correo=admin@centrodeportivo.com
AdminSeed__Password=Admin123
Cors__AllowedOrigins=https://URL-DEL-FRONTEND.up.railway.app
```

Notas:

- `DATABASE_URL=${{Postgres.DATABASE_URL}}` referencia la variable del servicio PostgreSQL dentro del mismo proyecto.
- Railway asigna `PORT` automaticamente.
- El backend ejecuta migraciones al iniciar con `Database.MigrateAsync()`.
- Si no existe un administrador, crea el usuario definido en `AdminSeed`.

## 4. Dominio publico

En el servicio del backend:

```text
Settings > Networking > Generate Domain
```

La URL quedara parecida a:

```text
https://sistema-deportivo-backend-production.up.railway.app
```

Probar:

```text
https://TU-BACKEND.up.railway.app/health
```

Debe responder:

```json
{ "status": "ok" }
```

## 5. Despues de crear el frontend

Cuando tengas la URL publica del frontend, regresar al backend y actualizar:

```text
Cors__AllowedOrigins=https://TU-FRONTEND.up.railway.app
```

Luego redeploy del backend.
