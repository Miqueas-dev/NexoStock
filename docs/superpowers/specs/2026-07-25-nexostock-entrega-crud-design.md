# NexoStock: diseño de la primera entrega

## Objetivo

Construir una aplicación ASP.NET Core MVC en .NET 10 para administrar el
catálogo, el inventario básico y los clientes de NexoStock. La entrega debe
ejecutarse desde Visual Studio, crear su base de datos en SQL Server LocalDB y
mostrar CRUD completos con vistas Razor generadas mediante scaffolding.

## Alcance de la entrega

La primera entrega incluye:

- Autenticación mediante ASP.NET Core Identity.
- Roles `Administrador` y `Vendedor`, creados al iniciar la aplicación.
- Usuario administrador de demostración creado al iniciar la aplicación.
- CRUD de categorías.
- CRUD de productos relacionados con una categoría.
- CRUD de clientes.
- Validaciones de servidor y cliente mediante Data Annotations.
- Búsqueda y paginación en los listados principales.
- Navegación adaptada al usuario autenticado.
- Base de datos creada y versionada mediante migraciones de Entity Framework.

## Autorización

- Las pantallas del sistema requieren iniciar sesión.
- El rol `Administrador` puede crear, editar y eliminar categorías, productos y
  clientes.
- El rol `Vendedor` puede consultar productos y administrar clientes.
- El vendedor no puede eliminar ni modificar categorías o productos.
- Los botones de la interfaz respetan las mismas reglas que los controladores.

## Modelo de datos

### ApplicationUser

Extiende `IdentityUser` y agrega `NombreCompleto`, obligatorio y con una longitud
máxima de 100 caracteres.

### Categoria

- `Id`: entero, clave primaria.
- `Nombre`: obligatorio, máximo 80 caracteres.
- `Descripcion`: opcional, máximo 250 caracteres.
- `Activo`: booleano, verdadero de forma predeterminada.
- Relación uno a muchos con `Producto`.

### Producto

- `Id`: entero, clave primaria.
- `Nombre`: obligatorio, máximo 120 caracteres.
- `Descripcion`: opcional, máximo 300 caracteres.
- `Precio`: decimal obligatorio, mayor que cero.
- `Stock`: entero obligatorio, igual o mayor que cero.
- `CategoriaId`: categoría obligatoria.
- `Activo`: booleano, verdadero de forma predeterminada.
- Relación muchos a uno con `Categoria`.

### Cliente

- `Id`: entero, clave primaria.
- `TipoDocumento`: obligatorio; valores permitidos `DNI` y `RUC`.
- `NumeroDocumento`: obligatorio, máximo 11 caracteres.
- `Nombres`: obligatorio, máximo 120 caracteres.
- `Correo`: opcional y con formato de correo válido.
- `Telefono`: opcional, máximo 15 caracteres.
- `Direccion`: opcional, máximo 200 caracteres.
- `Activo`: booleano, verdadero de forma predeterminada.

El número de documento de un cliente y el nombre de una categoría serán únicos
en la base de datos.

## Arquitectura

El proyecto conserva la estructura MVC utilizada por el profesor:

- `Models`: entidades y validaciones.
- `Data`: `ApplicationDbContext`, migraciones e inicialización de roles.
- `Controllers`: acciones MVC y autorización.
- `Views`: vistas Razor generadas por scaffolding y posteriormente ajustadas.
- `Services`: únicamente la inicialización de Identity en esta entrega.

Entity Framework Core se utilizará para el acceso a datos. No se incorporará un
repositorio genérico porque duplicaría las capacidades de EF Core y aumentaría
el trabajo antes de la presentación.

## Flujo de datos

El navegador envía formularios Razor a los controladores. Los controladores
validan `ModelState`, consultan o actualizan `ApplicationDbContext` y redirigen
al listado después de una operación exitosa. Las relaciones se cargan mediante
`Include` y los selectores de categoría utilizan `SelectList`.

## Manejo de errores

- Las solicitudes sin identificador o con registros inexistentes devuelven 404.
- Los formularios inválidos regresan a la vista mostrando sus mensajes.
- Las restricciones únicas se validan antes de guardar y también se refuerzan
  con índices únicos en SQL Server.
- Los errores de concurrencia durante una edición devuelven una validación
  comprensible en lugar de una excepción visible al usuario.

## Pruebas y verificación

- Pruebas unitarias para las validaciones y reglas de autorización que no sean
  generadas automáticamente.
- Compilación de la solución sin errores.
- Aplicación de migraciones en SQL Server LocalDB.
- Comprobación manual de inicio de sesión y de cada operación CRUD.
- Comprobación manual de que el rol `Vendedor` no accede a operaciones
  administrativas.

## Fuera de alcance

La primera entrega no incluye ventas, detalle de venta, movimientos de stock,
proveedores, compras, reportes ni recuperación de contraseña. Estos módulos se
agregarán después de consolidar los CRUD y la autenticación.

## Criterio de aceptación

La entrega se considera lista cuando un evaluador puede iniciar la aplicación,
acceder con el administrador de demostración, navegar por Categorías, Productos
y Clientes, y completar las operaciones de listado, detalle, creación, edición
y eliminación con validaciones visibles y datos persistidos en SQL Server.
