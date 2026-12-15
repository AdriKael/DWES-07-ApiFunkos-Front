<div align="center">

# 🍥 FunkoVerse

### Plataforma web de catálogo y gestión de Funkos

Aplicación desarrollada con **ASP.NET Core 10** que ofrece dos experiencias de navegación —**MVC** y **Razor Pages**— sobre una capa de negocio compartida. Integra persistencia con PostgreSQL y MongoDB, caché distribuida con Redis, autenticación con ASP.NET Core Identity y despliegue mediante Docker Compose.

<br>

![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-14-239120?style=for-the-badge&logo=csharp)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-17-4169E1?style=for-the-badge&logo=postgresql)
![MongoDB](https://img.shields.io/badge/MongoDB-8.0-47A248?style=for-the-badge&logo=mongodb)
![Redis](https://img.shields.io/badge/Redis-7-DC382D?style=for-the-badge&logo=redis)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?style=for-the-badge&logo=docker)

</div>

---

## 📋 Tabla de contenidos

- [🎯 Descripción](#-descripción)
- [🛠️ Tecnologías](#️-tecnologías)
- [🏗️ Arquitectura](#️-arquitectura)
- [✨ Funcionalidades](#-funcionalidades)
- [🧠 Decisiones de diseño](#-decisiones-de-diseño)
- [📁 Estructura del proyecto](#-estructura-del-proyecto)
- [🚀 Instalación y ejecución](#-instalación-y-ejecución)
  - [Desarrollo con Rider](#desarrollo-con-rider)
  - [Producción con Docker](#producción-con-docker)
- [⚡ Caché y rendimiento](#-caché-y-rendimiento)
- [🧪 Pruebas](#-pruebas)
- [🔐 Seguridad y configuración](#-seguridad-y-configuración)
- [🌍 Localización y divisas](#-localización-y-divisas)
- [🌱 Datos iniciales](#-datos-iniciales)

---

## 🎯 Descripción

**FunkoVerse** es una tienda web de figuras Funko desarrollada como proyecto de Entorno Servidor. La solución mantiene dos implementaciones de presentación independientes:

- **ASP.NET Core MVC:** controladores, acciones y vistas Razor.
- **Razor Pages:** páginas `.cshtml`, sus respectivos `PageModel` y handlers.

Ambas aplicaciones utilizan `FunkoApp.Shared`, donde se concentra la lógica de negocio y la infraestructura común. De este modo, las dos interfaces comparten las mismas entidades, servicios, validaciones, acceso a datos y reglas de funcionamiento.

### Objetivos principales

- Gestionar un catálogo de Funkos con categorías y proveedores.
- Permitir el registro, acceso y compra mediante carrito.
- Restringir las operaciones de administración a usuarios autorizados.
- Mantener una única capa de negocio para MVC y Razor Pages.
- Separar la persistencia relacional, documental y la caché.
- Disponer de entornos Docker diferenciados para desarrollo y producción.
- Verificar el comportamiento mediante pruebas unitarias y de integración.

---

## 🛠️ Tecnologías

### Backend y presentación

| Tecnología | Uso |
|---|---|
| **.NET 10 / C# 14** | Plataforma y lenguaje de desarrollo |
| **ASP.NET Core MVC** | Presentación basada en controladores y vistas |
| **ASP.NET Core Razor Pages** | Presentación basada en páginas y `PageModel` |
| **Entity Framework Core 10** | Acceso y mapeo de datos relacionales |
| **ASP.NET Core Identity** | Registro, autenticación, cookies y roles |
| **Razor** | Generación de interfaces HTML |
| **DataAnnotations** | Validación de modelos y formularios |

### Persistencia e infraestructura

| Tecnología | Uso |
|---|---|
| **PostgreSQL 17** | Funkos, categorías e información de Identity |
| **MongoDB 8** | Proveedores del catálogo |
| **Redis 7** | Caché distribuida y almacenamiento de sesión |
| **Docker** | Contenedorización de servicios y aplicaciones |
| **Docker Compose** | Orquestación de los entornos de desarrollo y producción |

### Calidad y pruebas

| Tecnología | Uso |
|---|---|
| **NUnit** | Ejecución de pruebas automatizadas |
| **Moq** | Simulación de dependencias en pruebas unitarias |
| **FluentAssertions** | Aserciones expresivas |
| **EF Core InMemory** | Persistencia aislada para pruebas |
| **WebApplicationFactory** | Pruebas de integración HTTP |
| **Bruno CLI** | Automatización de escenarios E2E |

---

## 🏗️ Arquitectura

La solución separa la presentación de la lógica de negocio. MVC y Razor Pages consumen los mismos servicios compartidos y utilizan los mismos almacenes de datos.

```text
                         ┌──────────────────────────┐
                         │       USUARIO WEB        │
                         └────────────┬─────────────┘
                                      │
                    ┌─────────────────┴─────────────────┐
                    │                                   │
          ┌─────────▼─────────┐               ┌─────────▼─────────┐
          │   ASP.NET MVC     │               │   RAZOR PAGES     │
          │   Puerto 5045     │               │   Puerto 5044     │
          └─────────┬─────────┘               └─────────┬─────────┘
                    │                                   │
                    └─────────────────┬─────────────────┘
                                      │
                         ┌────────────▼────────────┐
                         │     FunkoApp.Shared     │
                         │                         │
                         │  Servicios y validación │
                         │  Modelos y ViewModels   │
                         │  Seeders y configuración│
                         │  Caché y almacenamiento │
                         └────────────┬────────────┘
                                      │
                  ┌───────────────────┼───────────────────┐
                  │                   │                   │
          ┌───────▼────────┐  ┌───────▼────────┐  ┌───────▼────────┐
          │  PostgreSQL    │  │    MongoDB     │  │     Redis      │
          │                │  │                │  │                │
          │ Funkos         │  │ Proveedores    │  │ Caché          │
          │ Categorías     │  │                │  │ Sesión         │
          │ ASP.NET Identity│ │                │  │                │
          └────────────────┘  └────────────────┘  └────────────────┘
```

### Responsabilidades por capa

| Capa | Responsabilidad |
|---|---|
| **MVC** | Gestionar las peticiones mediante controladores y presentar las vistas |
| **Razor Pages** | Gestionar las peticiones mediante páginas y handlers |
| **FunkoApp.Shared** | Compartir modelos, servicios, validaciones, persistencia y configuración |
| **PostgreSQL** | Persistir el catálogo, las categorías y los usuarios |
| **MongoDB** | Almacenar los proveedores |
| **Redis** | Proporcionar caché distribuida y sesión |

---

## ✨ Funcionalidades

### 🍥 Catálogo de Funkos

- Consulta del catálogo y navegación por categorías.
- Ficha individual de cada Funko.
- Visualización de precios y datos del producto.
- Relación de cada Funko con su categoría y proveedor.
- Contador de visitas por producto.
- Preferencia de visualización del catálogo en formato de fichas o lista.

### 🧾 Administración del catálogo

- Alta de nuevos Funkos.
- Edición de los datos existentes.
- Baja lógica y recuperación de Funkos.
- Gestión de imágenes asociadas a los productos.
- Selección dinámica de categorías y proveedores.
- Acceso al panel de administración restringido al rol `Admin`.

### 🛒 Carrito de compra

- Añadir productos desde las tarjetas del catálogo o desde la ficha.
- Incrementar la cantidad al añadir un producto que ya está en la cesta.
- Consultar el resumen y las líneas del carrito.
- Quitar productos y vaciar la cesta.
- Mantener el contenido mediante sesión.

### 👤 Usuarios y autorización

- Registro de usuarios.
- Inicio y cierre de sesión mediante ASP.NET Core Identity.
- Gestión del perfil desde «Mi zona».
- Cambio de contraseña.
- Separación entre usuarios autenticados y administradores.
- Protección de las operaciones sensibles en el servidor.

### 🌐 Experiencia de usuario

- Localización de la interfaz en español, inglés y japonés.
- Conversión visual de importes a EUR, USD y JPY.
- Mensajes de confirmación mediante `TempData`.
- Validación de formularios en cliente y servidor.
- Protección antifalsificación en formularios POST.

---

## 🧠 Decisiones de diseño

### Capa compartida para las dos interfaces

MVC y Razor Pages no duplican la lógica de negocio. Ambas aplicaciones referencian `FunkoApp.Shared`, que contiene los servicios, modelos, validaciones, acceso a datos y componentes comunes. Esto permite mantener el mismo comportamiento sin acoplar la lógica a una tecnología de presentación concreta.

### ViewModels para las vistas

Las vistas no reciben directamente las entidades de persistencia. Utilizan modelos específicos de presentación, como `ListadoViewModel`, `FichaViewModel` y `AltaViewModel`.

Esta separación permite:

- Exponer únicamente los datos que necesita cada pantalla.
- Mantener los cálculos de presentación fuera de las entidades.
- Validar y transformar los datos de los formularios de forma tipada.
- Evitar que los cambios en la interfaz obliguen a modificar el modelo de dominio.

### Persistencia según el tipo de dato

| Almacén | Información | Justificación |
|---|---|---|
| **PostgreSQL** | Funkos, categorías y usuarios | Datos estructurados y relaciones consistentes |
| **MongoDB** | Proveedores | Persistencia documental independiente |
| **Redis** | Caché y sesión | Acceso rápido y estado compartido entre aplicaciones |

Las categorías se almacenan como registros (`CategoriaCatalogo`), no como un enum. Cada Funko conserva la referencia a su categoría y el identificador del proveedor almacenado en MongoDB.

### Desarrollo y producción separados

Los entornos utilizan archivos Compose diferentes:

- **Development:** las aplicaciones se ejecutan desde Rider y Docker proporciona PostgreSQL, MongoDB y Redis. Al iniciar una aplicación, se reinicializan los datos de desarrollo y se ejecutan los seeders.
- **Production:** las dos aplicaciones y los servicios de persistencia se ejecutan en contenedores. Los datos se conservan en volúmenes y los seeders solo inicializan almacenes vacíos.

---

## 📁 Estructura del proyecto

```text
DWES-07-ApiFunkos-Front/
│
├── FunkoApp/
│   ├── FunkoApp.slnx
│   │
│   ├── FunkoApp.Mvc/                 # Aplicación ASP.NET Core MVC
│   │   ├── Controllers/
│   │   ├── Views/
│   │   ├── wwwroot/
│   │   └── Program.cs
│   │
│   ├── FunkoApp.RazorPages/          # Aplicación ASP.NET Core Razor Pages
│   │   ├── Pages/
│   │   ├── wwwroot/
│   │   └── Program.cs
│   │
│   ├── FunkoApp.Shared/              # Lógica e infraestructura compartidas
│   │   ├── Data/
│   │   │   ├── Seed/
│   │   │   └── AppDbContext.cs
│   │   ├── Models/
│   │   ├── ViewModels/
│   │   ├── Services/
│   │   ├── Extensions/
│   │   └── Dtos/
│   │
│   ├── FunkoApp.Test/                # Pruebas automatizadas
│   │   ├── Unit/
│   │   ├── Integration/
│   │   └── Fixtures/
│   │
│   ├── Dockerfile.Mvc
│   └── Dockerfile.RazorPages
│
├── Bruno/                            # Colecciones de pruebas E2E
│   ├── 01-catalogo/
│   ├── 02-identidad/
│   ├── 03-crud/
│   ├── 04-carrito/
│   ├── 05-mvc/
│   └── environments/
│
├── docker-compose.dev.yml            # Infraestructura de desarrollo
├── docker-compose.prod.yml           # Stack de producción
├── .env.example                      # Plantilla de variables de entorno
└── README.md
```

---

## 🚀 Instalación y ejecución

### Requisitos previos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) o Docker Engine con Docker Compose
- [JetBrains Rider](https://www.jetbrains.com/rider/) (recomendado para ejecutar las aplicaciones en desarrollo)
- Node.js y npm, únicamente si se desea ejecutar las pruebas E2E con Bruno CLI.

### Desarrollo con Rider

En desarrollo, Docker se utiliza para levantar los servicios de infraestructura. Las aplicaciones MVC y Razor Pages se ejecutan desde Rider o desde la terminal.

**1. Iniciar PostgreSQL, MongoDB y Redis**

Desde la raíz del repositorio:

```bash
docker compose -f docker-compose.dev.yml up -d --wait
```

**2. Restaurar y compilar la solución**

```bash
dotnet restore FunkoApp/FunkoApp.slnx
dotnet build FunkoApp/FunkoApp.slnx
```

**3. Ejecutar la aplicación deseada**

Abre `FunkoApp/FunkoApp.slnx` en Rider y selecciona el perfil `Development` de MVC o Razor Pages.

También puedes iniciarlas desde la terminal:

```bash
# Razor Pages
dotnet run --project FunkoApp/FunkoApp.RazorPages
```

```bash
# MVC
dotnet run --project FunkoApp/FunkoApp.Mvc
```

**Direcciones locales:**

| Aplicación | Dirección |
|---|---|
| Razor Pages | `http://localhost:5044` |
| MVC | `http://localhost:5045` |
| PostgreSQL | `localhost:5432` |
| MongoDB | `localhost:27017` |
| Redis | `localhost:6379` |

> **Importante:** en `Development`, cada arranque de MVC o Razor Pages reinicializa PostgreSQL y la base de datos `funkos` de MongoDB y vuelve a cargar los datos mediante los seeders. No ejecutes ambas aplicaciones simultáneamente contra las mismas bases en este entorno, ya que las dos intentarán reinicializar los datos.

Para detener la infraestructura:

```bash
docker compose -f docker-compose.dev.yml down
```

Los volúmenes de desarrollo se conservan. El siguiente arranque de la aplicación volverá a inicializar los datos.

### Producción con Docker

En producción se despliegan las dos interfaces y los servicios de infraestructura mediante un único Compose.

**1. Preparar las credenciales**

Copia `.env.example` a `.env` en la raíz del repositorio:

```bash
cp .env.example .env
```

Edita `.env` y sustituye los valores de ejemplo por contraseñas seguras:

```dotenv
POSTGRES_PASSWORD=una_contrasena_larga_y_segura
MONGO_ROOT_PASSWORD=otra_contrasena_larga_y_segura
```

**2. Construir y arrancar todos los servicios**

```bash
docker compose -f docker-compose.prod.yml up -d --build
```

**3. Acceder a las aplicaciones**

| Aplicación | Dirección |
|---|---|
| MVC | `http://localhost:8081` |
| Razor Pages | `http://localhost:8082` |

**Comandos de administración:**

```bash
# Consultar el estado de los servicios
docker compose -f docker-compose.prod.yml ps

# Consultar los logs
docker compose -f docker-compose.prod.yml logs -f

# Detener los servicios conservando los volúmenes
docker compose -f docker-compose.prod.yml down
```

> **Advertencia:** no utilices `docker compose down -v` en producción salvo que quieras eliminar también los volúmenes persistentes y perder los datos almacenados.

En `Production` no se borran las bases de datos. El esquema se crea cuando es necesario y los seeders solo insertan los datos iniciales si los almacenes están vacíos. Las imágenes y los datos se conservan mediante volúmenes Docker.

---

## ⚡ Caché y rendimiento

Las dos aplicaciones comparten la configuración de caché definida en `FunkoApp.Shared`.

### Caché distribuida con Redis

Se utiliza `IDistributedCache` con Redis para almacenar temporalmente:

- Catálogo enriquecido con categoría y proveedor.
- Categorías.
- Proveedores.
- Datos de Funkos.

La caducidad configurada es de **cinco minutos**. Las operaciones que modifican el catálogo —alta, edición, baja, recuperación y compra— invalidan las claves correspondientes para evitar servir información desactualizada.

En desarrollo, Redis está disponible en `localhost:6379`. En producción se comunica internamente con los contenedores de las aplicaciones y no necesita publicar su puerto al host.

### Caché HTTP y compresión

Las dos interfaces comparten también la configuración para el endpoint público `GET /api/catalogo`:

- **Output Cache:** almacenamiento en servidor durante 60 segundos mediante la política `CatalogoPublico`.
- **Response Caching:** cabecera `Cache-Control: public, max-age=60`.
- **GZIP:** compresión de respuestas cuando el cliente envía `Accept-Encoding: gzip`, incluido el contenido `application/json`.

No se cachean las páginas completas de la tienda porque contienen información personalizada, como la identidad, las visitas y el resumen del carrito.

---

## 🧪 Pruebas

El proyecto incorpora pruebas unitarias y de integración con NUnit. Las pruebas de integración utilizan `WebApplicationFactory` para comprobar las aplicaciones mediante peticiones HTTP y EF Core InMemory para aislar la persistencia de los tests.

### Ejecutar la suite automatizada

Desde la raíz del repositorio:

```bash
dotnet test FunkoApp/FunkoApp.Test/FunkoApp.Test.csproj
```

Para compilar en modo Release y ejecutar las pruebas:

```bash
dotnet test FunkoApp/FunkoApp.Test/FunkoApp.Test.csproj --configuration Release
```

### Cobertura de las pruebas

| Área | Comprobaciones |
|---|---|
| **Servicios** | Alta, edición, baja lógica, recuperación y duplicados |
| **Carrito** | Añadir, incrementar cantidades, quitar, vaciar y obtener resumen |
| **ViewModels y mappers** | Conversión entre modelos de formulario y entidades |
| **Model binding** | Conversión y validación de valores decimales |
| **Controladores MVC** | Respuestas, edición y protección frente a identificadores manipulados |
| **Razor Pages** | Rutas, páginas, handlers y operaciones CRUD |
| **Integración MVC** | Catálogo, autenticación, autorización, carrito y administración |
| **Integración Razor Pages** | Catálogo, autenticación, autorización, carrito y administración |
| **Caché y compresión** | Cabeceras de caché y negociación GZIP |

### Pruebas End-to-End con Bruno

La colección `Bruno/` automatiza escenarios HTTP de catálogo, identidad, CRUD, carrito y la visión MVC.

Para ejecutar las pruebas:

```bash
npm install -g @usebruno/cli
cd Bruno
bru run --env local
```

Las aplicaciones que se prueben deben estar levantadas y disponibles en las direcciones configuradas en el entorno `local`.

---

## 🔐 Seguridad y configuración

### Autenticación y autorización

La autenticación se gestiona mediante ASP.NET Core Identity sobre PostgreSQL.

- Registro e inicio de sesión con correo y contraseña.
- Política de contraseñas configurada en Identity.
- Roles para diferenciar usuarios y administradores.
- Protección del panel de administración mediante autorización en el servidor.
- Cierre de sesión y actualización de la identidad tras cambiar la contraseña.

### Validación y protección de formularios

- Validación de entrada mediante DataAnnotations.
- Validación del lado del servidor, independientemente de JavaScript.
- Tokens antifalsificación en los formularios POST.
- Comprobación de que el identificador recibido en una operación de edición coincide con el recurso de la ruta.
- Mensajes de acceso fallido que no revelan si el correo o la contraseña son incorrectos.

### Almacenamiento de imágenes

La subida y gestión de imágenes se centraliza en `IStorageService` y `StorageService`, dentro de `FunkoApp.Shared`.

El servicio comprueba la extensión permitida, el tamaño máximo y la firma del contenido (*magic bytes*). Los nombres de archivo los genera el servidor y las rutas se validan para impedir que una descarga acceda a ficheros fuera del directorio de almacenamiento.

En producción, las imágenes se conservan en el volumen Docker compartido por las dos aplicaciones.

### Variables y secretos

Las credenciales de producción se configuran mediante variables de entorno y el archivo `.env`, que no debe subirse al repositorio.

Las conexiones principales se configuran mediante:

| Configuración | Uso |
|---|---|
| `ConnectionStrings:FunkoApp` | Conexión con PostgreSQL |
| `MongoDB:ConnectionString` | Conexión con MongoDB |
| `MongoDB:DatabaseName` | Base documental de proveedores (`funkos`) |
| `Cache:Redis:ConnectionString` | Conexión con Redis |

Docker Compose inyecta las conexiones usando los nombres de servicio internos (`postgres`, `mongodb` y `redis`). No se debe utilizar `localhost` para comunicar contenedores entre sí.

---

## 🌍 Localización y divisas

La interfaz dispone de recursos de localización para las siguientes culturas:

| Cultura | Idioma | Moneda mostrada |
|---|---|---|
| `es-ES` | Español | EUR |
| `en-US` | Inglés | USD |
| `ja-JP` | Japonés | JPY |

La selección de idioma se realiza mediante el selector de cultura y se conserva en la cookie estándar `.AspNetCore.Culture`.

La conversión de divisas se aplica únicamente a los importes mostrados en la interfaz. Los precios almacenados en PostgreSQL y los importes internos utilizados por el carrito permanecen en euros.

Los tipos de conversión son valores manuales orientativos:

- `1 EUR = 1.08 USD`
- `1 EUR = 160 JPY`

No representan cotizaciones en tiempo real.

---

## 🌱 Datos iniciales

Los seeders se encuentran en `FunkoApp.Shared/Data/Seed/` y preparan los datos necesarios para iniciar la tienda.

- **Categorías:** ocho categorías de catálogo.
- **Funkos:** 24 productos de referencia.
- **Proveedores:** Grupo Cladellas, Extended Play y Kilumio.
- **Usuarios:** cuenta de administración y datos necesarios para Identity.

Los Funkos se relacionan con su categoría en PostgreSQL y con su proveedor en MongoDB. Los proveedores se crean mediante operaciones *upsert* con identificadores estables, de forma que las referencias asignadas por `FunkoSeeder` se mantengan coherentes.

---

<div align="center">

### ⭐ FunkoVerse

*Proyecto de desarrollo web con ASP.NET Core 10, MVC, Razor Pages, PostgreSQL, MongoDB, Redis y Docker.*

</div>
