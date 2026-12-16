<<<<<<< HEAD
# DWES-07-ApiFunkos-Front

Tienda de Funkos (**FunkoVerse**) para la Práctica 3 de Entorno Servidor, construida
en sus dos visiones sobre la misma capa de negocio compartida (`FunkoApp.Shared`).

## Cómo se ejecuta

```bash
dotnet restore
dotnet build

# Visión Razor Pages → http://localhost:5044
dotnet run --project FunkoApp/FunkoApp.RazorPages

# Visión MVC → http://localhost:5045
dotnet run --project FunkoApp/FunkoApp.Mvc
```

La base de datos es EF Core **InMemory** (la persistencia de laboratorio que pide el
enunciado): en Development se siembra el catálogo de ejemplo en cada arranque.

## Decisiones tomadas

### Por qué la vista no pinta la entidad directamente

Las vistas de este proyecto no pintan nunca la entidad `Funko`: pintan un **ViewModel**
(`ListadoViewModel`, `FichaViewModel` o `AltaViewModel`) que la representa. Motivos:

1. **La entidad modela el negocio; la vista pinta una pantalla.** La entidad `Funko`
   vive en `FunkoApp.Shared/Models` y sus propiedades son las que pide el enunciado
   para el catálogo. Cada pantalla, en cambio, necesita lo suyo: el listado el
   recuento, la ficha el precio con IVA, el formulario sus opciones de categoría.
   Eso se calcula en el ViewModel, no en el `.cshtml`.
2. **Los datos de presentación no son propiedades del producto.** Como dice el ejemplo
   de clase (`02-ProductosMvc`, sección *El ViewModel expone solo lo que pide la vista*),
   un producto no *tiene* "sugerencias" ni "precio con IVA": esos datos son de
   presentación y viven en el ViewModel. El servicio no se entera y la entidad no crece.
3. **Desacoplamiento en los dos sentidos.** Si cambia la entidad (una propiedad nueva,
   otro origen de datos), se ajustan el servicio y los ViewModels y las vistas siguen
   pintando; y si cambia el diseño de una pantalla, no se toca la entidad.
4. **Tipado de verdad.** El modelo llega con `@model` y el compilador comprueba los
   nombres de propiedades antes de ejecutar nada. La alternativa (`ViewData`) guarda
   `object?` y falla en tiempo de ejecución: sirve para mensajes sueltos, no para el
   catálogo (apuntes del punto 08, §8.4.1).
5. **La vista pinta; no decide.** Las reglas (calcular el IVA, normalizar textos,
   convertir el formulario en entidad con `ToEntity()`) son comportamiento de los
   objetos ViewModel —la POO de la tarea 5— y no código suelto dentro del HTML.

## La tienda en páginas (tarea 6)

Cada pantalla de la visión Razor Pages es una página con su `@page`, su PageModel y
sus handlers `OnGet`/`OnPost`:

| Página | Ruta | PageModel | Handlers |
|---|---|---|---|
| Portada | `/` | `IndexModel` | `OnGetAsync` |
| Catálogo | `/Catalogo` | `CatalogoModel` | `OnGetAsync` |
| Categorías | `/Categorias` | `CategoriasModel` | `OnGetAsync` |
| Ficha | `/funkos/{id:int}` | `FichaModel` | `OnGetAsync` |
| Gestión | `/Admin/Funkos` | `FunkosModel` | `OnGetAsync`, `OnPostSaveAsync`, `OnPostDeleteAsync` |
| Acceso / Salida | `/Auth/Login`, `/Auth/Logout` | `LoginModel`, `LogoutModel` | `OnPostAsync`, `OnGetAsync` |

## Migración MVC → Razor Pages (tarea 6)

Se migró **una acción de MVC vista a vista**: `FunkosController.Detalle` (visión MVC)
se trasladó a la página `Pages/Funkos/Ficha` (visión Razor Pages), con el mismo HTML,
la misma lógica y las mismas respuestas.

| En la acción MVC | En la página Razor Pages |
|---|---|
| `Detalle(long id, ...)` | `OnGetAsync(long id, ...)` (el handler que busca el verbo GET) |
| `[HttpGet("funkos/{id:int}")]` | `@page "~/funkos/{id:int}"` |
| `return View(new FichaViewModel(funko))` | `return Page()` con `Funko` y `PrecioConIva` en el PageModel |
| `FichaViewModel.PrecioConIva` | `FichaModel.PrecioConIva` |
| `return NotFound()` si no existe | `return NotFound()` idéntico |

La diferencia de arquitectura es esa última fila de la tabla de equivalencias: en MVC
la vista pinta un **ViewModel** que le manda la acción; en Razor Pages el **PageModel**
expone las propiedades que la vista pinta. Los dos caminos llevan al mismo HTML.

**Comprobación de que responde igual** (las dos aplicaciones en marcha, misma URL
`/funkos/1`):

| Petición | Visión Razor Pages | Visión MVC |
|---|---|---|
| `GET /funkos/1` | 200, «Batman», 30,19 € | 200, «Batman», 30,19 € |
| `GET /funkos/99` | 404 | 404 |
| `GET /funkos/abc` | 404 | 404 |

### La colisión de rutas y cómo se resolvió

La página migrada tenía que responder **en la misma URL que la acción** (`/funkos/1`),
y ahí apareció el choque de las dos formas de declarar rutas:

- **La ruta de una página cuelga de su carpeta.** Con `@page "{id:int}"` en
  `Pages/Funkos/Ficha.cshtml`, la URL que responde es `/Funkos/Ficha/{id}`, no
  `/funkos/{id}`: la misma página con dos direcciones distintas según la visión, y
  la migración "no respondería igual".
- **Solución: anclar la plantilla con `~`.** `@page "~/funkos/{id:int}"` pone la ruta
  desde la raíz del sitio y la página responde exactamente en `/funkos/1`, como la
  acción `[HttpGet("funkos/{id:int}")]` del controlador. Es la misma equivalencia que
  traen los ejemplos de clase: `@page "~/producto/{id:int}"` ↔ `[Route("producto/{id:int}")]`.
- **Comprobación:** la dirección colgada de la carpeta (`/Funkos/Ficha/1`) ahora
  devuelve **404**: cada página tiene una sola ruta y no hay dos URLs para la misma
  pantalla. Y como la plantilla lleva `:int`, `/funkos/abc` tampoco encaja (**404**)
  y ninguna otra página (`/Catalogo`, `/Categorias`, `/Admin/Funkos`, `/Auth/*`)
  compite por `/funkos/{id}`.

## Validaciones y seguridad (tarea 8)

- **Validación en servidor con atributos y avisos en la vista.** Los datos del formulario
  se validan con DataAnnotations en `AltaViewModel` (`Required`, `StringLength`, `Range`)
  y la vista pinta sus avisos con `asp-validation-for` y `asp-validation-summary`. Los
  formularios enganchan además `_ValidationScriptsPartial` para el chequeo en el cliente,
  pero **el servidor vuelve a validar siempre**: con JavaScript desactivado, un envío con
  el nombre vacío responde **200** con el aviso «El nombre es obligatorio» y **no guarda
  nada** (comprobado con `curl`). El orden de la acción es el del ejemplo: primero el
  `ModelState`, después convertir el modelo y tocar el disco.
- **Token antifalsificación.** El Form Tag Helper emite el campo oculto
  `__RequestVerificationToken` junto a su cookie. En la visión MVC los POST lo exigen con
  `[ValidateAntiForgeryToken]`; en Razor Pages lo exige el propio framework en los handlers
  de POST. **Comprobado con `curl`**: un envío sin token responde **400** y no toca nada
  (en las dos visiones), y el mismo envío con token sigue funcionando.
- **Revisión de `Html.Raw`.** Ninguna vista de las dos visiones usa `Html.Raw`,
  `HtmlString` ni `IHtmlContent`: todos los datos del usuario se pintan escapados. Ya se
  comprobó en la tarea 2 con un `<script>` en el nombre de un funko, que sale como texto.
- **El aviso de acceso fallido no delata.** El acceso responde con un único mensaje —
  «Usuario o contraseña incorrectos.» — que no dice cuál de los dos datos falló: revelarlo
  ayudaría a adivinar correos válidos. La página de acceso actual es provisional (la
  sustituye Identity en la tarea 11) y el ejemplo mantiene exactamente esta misma regla
  de un solo mensaje.

## La foto del funko: ficheros (tarea 9)

- **Subida con `IFormFile`.** El campo `ImagenFile` del `AltaViewModel` viaja en un
  formulario `enctype="multipart/form-data"` (sin ese atributo el fichero llega vacío).
  El ViewModel solo transporta el fichero: **toda la decisión de guardarlo vive en
  `FunkoApp.Shared/Services/Storage/`** (`IStorageService`, `StorageService` y
  `StorageResult`, como el ejemplo).
- **Las comprobaciones, en orden:** extensión (lista blanca `Storage:AllowedExtensions`
  en `appsettings.json`), tamaño por fichero (`Storage:MaxFileSize`, 5 MB) y **firma**
  de los primeros bytes (`FF D8 FF` en JPEG, la firma de 8 bytes del PNG, `GIF87a`/`GIF89a`
  en GIF): renombrar un `.exe` a `.jpg` no basta. Si algo falla, el formulario vuelve
  con el motivo y no se guarda nada a medias.
- **El nombre lo decide el servidor:** `fecha_guid8_nombre-saneado.extensión`
  (por ejemplo `20261205211650_f8438a28_foto.png`), de modo que dos subidas con el mismo
  nombre no se pisan y un nombre con `../` no escribe fuera del almacén (`uploads/funkos/`
  dentro de `wwwroot`, que el propio servicio crea).
- **Descarga con `File`/`PhysicalFile`** y `Content-Disposition: attachment`, igual en las
  dos visiones (`GET /Funkos/Descargar?ruta=...`). La ruta pública se resuelve contra
  `wwwroot` con `GetPhysicalPath`, que devuelve `null` si la ruta **escapa del directorio**
  (`../../appsettings.json`, rutas absolutas): la respuesta es **404** y no se sirve nada.
  Comprobado en las dos visiones; el enlace de descarga sirve igual para una imagen subida
  que para la de por defecto.
- El techo `[RequestSizeLimit(10 MB)]` corta la petición antes de leerla entera. En la
  visión MVC va en la acción; en Razor Pages **va en la clase del PageModel, no en el
  handler** (el compilador lo exige con el error `MVC1001`, el mismo que documenta el
  ejemplo para los atributos de autorización).

## Estado: visitas, avisos y cesta (tarea 10)

- **Sesión.** `SessionConfig.AddSessionState` registra el almacén en memoria y la cookie
  de sesión (`HttpOnly`, `IsEssential`, 20 minutos de inactividad), con **un nombre por
  visión** (`.AspNetCore.Session.RazorPages` / `.AspNetCore.Session.Mvc`): las cookies
  ignoran el puerto y, sin nombres distintos, las dos apps se pisarían la sesión.
  `UseSession()` va después de `UseRouting()`, porque es quien entrega la cesta a cada página.
- **Contador de visitas en sesión.** La portada cuenta las visitas del visitante en la
  sesión (`ViewData["Visitas"]`): la primera visita crea el contador y desde ese momento
  **aparece la cookie de sesión** en F12 (*Application > Cookies*). Comprobado: `Visita nº 1`,
  `Visita nº 2`…
- **Aviso «funko añadido» con TempData.** Añadir, quitar y vaciar la cesta son POST con el
  patrón PRG: el POST devuelve **302** y el mensaje viaja en TempData, que sobrevive una
  petición y se borra al leerse. Comprobado que el aviso aparece en la siguiente petición
  y no después.
- **Cesta en sesión.** `ICartService`/`CartService` sobre la sesión, con las líneas como
  objetos completos guardados por JSON (`SessionExtensions.SetJson`/`GetJson`). Añadir el
  mismo funko sube la cantidad de su línea; el componente `resumen-carrito` del layout pide
  el resumen en cada petición y pinta el contador del menú.
- **Cookie de preferencias.** `ViewPreference` guarda el modo del catálogo (fichas o lista)
  en una cookie que escribe el servidor con **`HttpOnly` y `Expires`** (más `SameSite=Lax`
  y `Path=/`). Comprobado en las cabeceras:
  `Set-Cookie: preferencia_vista=lista; expires=...; path=/; samesite=lax; httponly`.
  Un valor manipulado cae en el modo por defecto.
- **Comprobación de la cookie de sesión manipulada:** al cambiar **un solo carácter** de la
  cookie, el servidor no puede descifrarla y **monta datos nuevos** (la cesta vuelve a estar
  vacía y el log muestra `Error unprotecting the session cookie`): cada visitante con su
  sesión, como debe ser.

## Dueños de la tienda con Identity (tarea 11)

- **Identity sobre el `AppDbContext`.** `AppUser : IdentityUser` y `AppDbContext :
  IdentityDbContext<AppUser>`: las tablas de usuarios y las del catálogo conviven en el
  mismo contexto (la llamada a `base.OnModelCreating` es la que crea el esquema de Identity).
  `AuthenticationConfig.AddIdentityCookies("RazorPages")` registra `AddIdentity` con sus
  **políticas** (clave de 8+ caracteres con mayúscula, dígito y símbolo; correo único) y
  configura la cookie de identidad con nombre por visión, `LoginPath = /Account/Login` y
  `AccessDeniedPath = /Account/AccessDenied`.
- **Alta y acceso con correo y clave.** `Pages/Account/`: `Registro` (alta, con la política
  de claves rechazando las flojas), `Login` (acceso con `PasswordSignInAsync` y **un solo
  mensaje** para correo y clave), `Salir` (`SignOutAsync`, que **borra la identidad**) y
  `AccessDenied` (la página de acceso denegado).
- **Zona de gestión con `[Authorize(Roles = "Admin")]`** sobre `/Admin/Funkos`, con el rol
  sembrado por `UserSeeder` (`admin@funkoverse.es` / `Clave1234!`). Comprobado: sin identidad
  redirige al acceso, el admin entra al panel, **un usuario sin rol recibe la página de
  acceso denegado** y el cierre de sesión devuelve el menú al estado anónimo.

## CRUD completo de funkos (ampliación)

- **La edición que faltaba en la visión MVC.** `FunkosController.Editar` (GET precarga y
  POST guarda) con la estructura del `ProductosController.Editar` del ejemplo
  `03-ProductosFormularios`: PRG con `TempData`, antiforgery, `[Authorize(Roles = "Admin")]`
  y la **«Alternativa A»** —el `Id` de la ruta y el del campo oculto tienen que coincidir—.
  En la visión Razor Pages el CRUD ya estaba en `/Admin/Funkos` (alta, `?editar=` y baja).
- **`[FromRoute]` en el `id` de la edición (UD02, 4.3.4.3).** Sin este atributo, el enlazado
  mira el formulario **antes** que la ruta: un campo `Id` manipulado con F12 alimentaba al
  parámetro `id` y la comprobación no servía de nada (comprobado: el POST tramposo llegó a
  editar otro registro). Con `[FromRoute]` el id solo puede venir de la ruta y la
  «Alternativa A» del ejemplo pasa a ser real.
- **El partial `_FormularioFunko`** compartido por `Alta.cshtml` y `Editar.cshtml`, como el
  `_FormularioProducto` del ejemplo: la única diferencia entre alta y edición está en el
  modelo y en el campo oculto `Id`. La precarga vive en `AltaViewModel.ToFormViewModel`,
  para que las dos visiones la hagan igual.
- **La imagen se conserva al editar.** El formulario lleva un campo oculto con la ruta
  actual (`Alta.Imagen` / `Imagen`): si no se sube otra, `ToEntity` conserva esa ruta
  (antes se perdía porque el formulario no la devolvía).
- **Nombre único también al editar.** Un test descubrió que `UpdateAsync` confiaba solo en
  la excepción del índice único, que **EF Core InMemory no hace cumplir**: dos funkos podían
  quedar con el mismo nombre y el aviso del formulario nunca saldría. Ahora `UpdateAsync`
  lleva la misma comprobación previa que `CreateAsync` (decisión confirmada).

## El carrito desde la tarjeta y las casillas a su tamaño (ampliación)

- **«Añadir al carrito» en `_TarjetaFunko`** (las dos visiones): el mismo formulario POST con
  su token que ya había en la ficha, para portada, catálogo y categorías. En la vista MVC en
  modo lista no se pone porque la fila entera ya es un enlace.
- **Las casillas ya no son enormes.** La regla `.admin-form input:not([type=file])` les
  aplicaba los 43px de alto de los campos de texto. Ahora se excluyen, tienen su tamaño
  normal (`16px`, con `accent-color`) y su etiqueta va en línea (`label.casilla`): las
  etiquetas del alta/edición y el «Mantener la sesión abierta» de los accesos.

## Pruebas: unitarias, de integración y E2E (ampliación)

Los tests son **del back** (código de servidor) y usan lo explicado en **UD02**
(`28-testing.md` y `10-pruebas-despliegue.md`): pirámide de tests, AAA, NUnit + FluentAssertions
+ Moq con `Verify`, y `WebApplicationFactory` para integración. Los E2E van con **Bruno**
(selección confirmada), siguiendo los apuntes de DAW 06 (`04-Automatizacion-APIs.md` 4.3 y
`05-Pruebas-E2E.md` 5.1: Bruno para flujos HTTP, no para interacción de DOM).

**Proyecto `FunkoApp.Test`** (naming del `ProductosWeb.Test` del ejemplo 03), con
`[Category("Unit")]` y `[Category("Integration")]`:

| Batería | Qué cubre | Cómo |
| --- | --- | --- |
| `Unit/Services/FunkoServiceTests` | CRUD del catálogo: alta, duplicados, edición (sin tocar la baja lógica), nombre repetido, baja lógica y casos inexistentes | `AppDbContext` real sobre **EF Core InMemory** (decisión confirmada: el servicio no tiene repositorio que mockear, y así lo hace el `ProductosWeb.Test` del ejemplo) |
| `Unit/Services/CartServiceTests` | La cesta: añadir, repetido, quitar, vaciar, resumen y el aviso de «sin petición detrás» | `SesionFake` + `AccessorFake` (dobles escritos en el proyecto de tests, como el «IValueProvider de prueba» del ejemplo) |
| `Unit/ViewModels` y `Unit/Mappers` | `ToEntity`/`ToFormViewModel` y `FunkoMapper` | Objetos reales, sin mocks (clases puras) |
| `Unit/Binders` | El binder de decimales (coma, punto, vacío, no numérico) y su proveedor | `ProveedorDeValoresFake` + contextos simulados con **Moq** y su `Verify` |
| `Unit/Controllers/FunkosControllerTests` | Las decisiones del controlador MVC, sobre todo la edición | **Moq** sobre `IFunkoService`/`IStorageService` con `Verify`: el `Id` manipulado no debe llamar a `UpdateAsync` (`Times.Never`) |
| `Integration/RazorPagesTests` y `Integration/MvcTests` | La app entera por HTTP: portada/catálogo/fichas 200 y 404, gestión protegida, **ciclo CRUD con el admin**, carrito y el `Id` manipulado | `WebApplicationFactory` (28.10) con la base InMemory **por fábrica** (el ejemplo cambia el `DbContextOptions`; el nombre se decide una vez, no por scope) |

**Colección E2E `Bruno/`** (39 peticiones, 59 aserciones): `01-catalogo` (lecturas y el 404),
`02-identidad` (sin identidad, acceso del admin, alta de un usuario sin rol y acceso
denegado), `03-crud` (alta, formulario inválido, edición, baja y salida del catálogo),
`04-carrito` (añadir desde la tarjeta, quitar y vaciar) y `05-mvc` (el mismo ciclo en MVC y
el **intento con el `Id` manipulado**). Cada caso prepara sus datos con nombres únicos, así
que la colección se puede repetir.

```
dotnet test FunkoApp.Test/FunkoApp.Test.csproj      # 56 tests: 43 unit + 13 integración
cd Bruno && bru run --env local                     # 39 peticiones E2E (los dos servidores arriba)
```

Ojo con el formato: la CLI de Bruno instalada (4.3.0) usa la gramática v2 (`get { url: ... }`,
`script:pre-request`, `settings { followRedirects: false }`). Ese último ajuste es el que
permite comprobar los **302** del patrón PRG: por defecto Bruno sigue las redirecciones y
`res.getStatus()` devuelve el 200 final.

## Repaso de clase: identidad, compra, catálogo, Mi zona y contador de vistas

Los cinco puntos remarcados en clase, en las dos visiones y dentro del mismo margen
(UD03 hasta el apartado 19):

- **1. Autenticación y autorización de usuario y Admin.** Dos niveles: `[Authorize]`
  (cualquier cuenta identificada, que es quien puede comprar) y
  `[Authorize(Roles = UserSeeder.RolAdmin)]` (la gestión del catálogo). El servidor
  vuelve a comprobarlo en cada acción aunque alguien escriba la URL a mano.
- **2. Comprar funkos.** El botón «Añadir al carrito» lo ve todo el mundo (tarjetas y
  ficha), pero sin identidad la petición **redirige al acceso**: en MVC con
  `[Authorize]` en la acción `Anadir` (19.3.3) y en Razor Pages con la comprobación en
  el handler, porque allí el `[Authorize]` se aplica a la página entera y la cesta se
  puede seguir mirando sin identificarse.
- **3. Catálogo con los botones solo para el Admin.** En el catálogo público aparecen
  «Nuevo (Añadir un Funko)», «Actualizar» y «Borrar» solo con `User.IsInRole("Admin")`
  (19.8.10). La vista solo decide qué se pinta: la regla de verdad está en el servidor.
- **4. Crear cuenta, Acceso, Cerrar sesión y Mi zona.** Los cuatro botones en el menú.
  `Pages/Account/MiCuenta` y `Views/Cuenta/MiCuenta` (el `MiCuenta` de la gestión de
  cuentas) enseñan el perfil —el correo viene de la claim de la cookie de identidad— y
  el rol, y cambian la contraseña con `UserManager.ChangePasswordAsync`, que vuelve a
  aplicar la política de claves. Tras el cambio se refresca la identidad con
  `SignInManager.RefreshSignInAsync`.
- **5. Contador de vistas por funko.** El contador es un dato **de todos** (punto 17.5.1:
  «el recuento de reproducciones de un vídeo es de todos»), así que vive en el servicio
  `ContadorVistas` registrado como `AddSingleton` (el `ContadorAltas` del reto 17.9).
  La ficha de cada funko —su plantilla— suma una vista al mostrarse y enseña el total.

Comprobado en las dos visiones: el anónimo no ve los botones de gestión y su compra
accede en el **302** del login; el admin ve los tres botones y entra en Mi zona; la
ficha pasa de «1 vistas» a «2 vistas»; el cambio de contraseña rechaza las claves que
no coinciden y la clave vieja deja de servir. La batería: **85/85 tests** (el back,
`FunkoApp.Shared`, mantiene su **97,8%** de cobertura) y **41 peticiones E2E / 63
aserciones** con Bruno.
=======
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
>>>>>>> dev
