# gestion-gym-app
Repositorio Proyecto Final ORT ATI 263478
## Estructura

La API está en la carpeta `WebApi` y se organiza en cuatro proyectos por capa (ver DT-01 en `docs/decisiones-tecnicas.md`):

- **Domain**: entidades.
- **AppLogic**: casos de uso y DTOs.
- **DataAccess**: DbContext y acceso a datos con Entity Framework Core.
- **WebApi**: controllers y endpoints.

## Cómo correr la API en local

### Requisitos

- .NET 10 SDK
- Docker Desktop

### 1. Levantar SQL Server en Docker

```
docker run -d --name gestionfitness-sql -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<tu-contraseña>" -p 14330:1433 -v gestionfitness-sql-data:/var/opt/mssql mcr.microsoft.com/mssql/server:2022-latest
```

- La contraseña debe tener al menos 8 caracteres, con mayúscula, minúscula, número y símbolo. En cmd, evitar `& ^ % ! " |`.
- Se usa el puerto 14330 para no chocar con un SQL Server instalado localmente.
- El volumen `gestionfitness-sql-data` conserva los datos aunque se borre el contenedor. SQL Server toma la contraseña solo la primera vez que inicializa el volumen: para cambiarla, hay que borrar también el volumen.
- Las veces siguientes alcanza con `docker start gestionfitness-sql`.

### 2. Crear la base de datos

Esperar unos 30 segundos a que SQL Server arranque y ejecutar:

```
docker exec gestionfitness-sql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "<tu-contraseña>" -C -Q "CREATE DATABASE GestionFitnessLocal"
```

### 3. Configurar la cadena de conexión

La cadena se guarda con user secrets, fuera del repositorio. Desde `WebApi/WebApi`:

```
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,14330;Database=GestionFitnessLocal;User Id=sa;Password=<tu-contraseña>;TrustServerCertificate=True"
```

`TrustServerCertificate=True` acepta el certificado de prueba del contenedor; se usa solo en local.

### 4. Aplicar las migraciones

Las herramientas de Entity Framework leen la conexión de la variable de entorno `GESTIONFITNESSAPP_DB` (ver `AppDbContextFactory`). Requiere `dotnet-ef` (`dotnet tool install --global dotnet-ef`). Desde `WebApi`, en la misma ventana:

```
set "GESTIONFITNESSAPP_DB=<la misma cadena del paso 3>"
dotnet ef database update --project DataAccess --startup-project WebApi
```

`set` define la variable solo para esa ventana, así la contraseña no queda guardada. Para evitar errores de tipeo, conviene copiar la cadena desde `dotnet user-secrets list`.


### 5. Ejecutar

Desde `WebApi`:

```
dotnet run --project WebApi
```

Para comprobar que la API responde y se conecta a la base: `http://localhost:5113/health` debe devolver `Healthy`.