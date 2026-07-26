# Diseño del frontend de NexoStock

## Objetivo

Transformar la apariencia predeterminada generada por scaffolding en una interfaz tecnológica, profesional y consistente, sin alterar el funcionamiento actual de los CRUD, Identity ni la autorización por roles.

## Identidad visual

La interfaz usará una composición híbrida: navegación oscura y área de trabajo clara.

- Negro tecnológico `#0B0F17`: barra lateral y fondos principales oscuros.
- Gris carbón `#1E293B`: tarjetas destacadas y secciones oscuras.
- Blanco `#FFFFFF`: texto sobre fondos oscuros.
- Azul eléctrico `#2563EB`: acciones principales y estados activos.
- Morado cyber `#7C3AED`: indicadores especiales y degradados.
- Cian digital `#06B6D4`: detalles, resaltados y estados informativos.

Los degradados se aplicarán con moderación:

- Azul a morado para acciones y encabezados principales.
- Morado a cian para detalles destacados.
- Las tablas y los formularios conservarán fondos claros para asegurar su legibilidad.

## Estructura general

`Views/Shared/_Layout.cshtml` contendrá:

- Una barra lateral oscura con la marca NexoStock.
- Opciones Inicio, Ventas, Productos, Clientes y Categorías, según el rol autorizado.
- Una barra superior con el usuario autenticado, su contexto de sesión y la opción de cerrar sesión.
- Un área central clara y adaptable donde se renderizará cada vista.

En pantallas pequeñas, la navegación deberá poder contraerse sin ocultar el contenido principal.

## Componentes visuales

### Inicio

- Encabezado de bienvenida.
- Tarjetas de acceso a los módulos autorizados.
- Espacios preparados para futuros indicadores de ventas, stock bajo y actividad reciente.

### Listados

- Título y descripción del módulo.
- Buscador o filtros existentes.
- Botón principal para crear un registro cuando el rol lo permita.
- Tabla dentro de una tarjeta.
- Insignias para estados activos e inactivos.
- Botones consistentes para ver, editar y eliminar.

### Formularios

- Campos agrupados dentro de una tarjeta clara.
- Etiquetas y mensajes de validación legibles.
- Acción principal destacada y acción para regresar claramente diferenciada.

### Detalles y eliminación

- Información agrupada en secciones.
- La eliminación tendrá una advertencia roja visible y una confirmación explícita.
- Se conservarán todas las protecciones de negocio ya implementadas.

### Inicio de sesión

- Tarjeta centrada con identidad visual de NexoStock.
- Fondo oscuro y acentos de degradado.
- Campos claros y accesibles.
- Cada campo de contraseña tendrá un botón de ojo para alternar entre mostrar y ocultar.

## Distribución de responsabilidades

- `wwwroot/css/site.css`: variables de color, degradados, disposición general, navegación, tarjetas, tablas, formularios y adaptación móvil.
- `wwwroot/js/site.js`: comportamiento reutilizable para mostrar u ocultar campos de contraseña.
- `Views/Shared/_Layout.cshtml`: estructura común de navegación y contenido.
- `Views/Shared/_LoginPartial.cshtml`: información de sesión y cierre de sesión.
- `Views/Home/Index.cshtml`: panel inicial.
- Vistas de Categorías, Productos y Clientes: uso de los componentes visuales comunes sin duplicar reglas de estilo.

No se agregarán dependencias visuales externas en esta etapa. Se reutilizarán Bootstrap y los recursos ya instalados.

## Comportamiento y seguridad

- Mostrar una contraseña solo cambiará el tipo visual del campo entre `password` y `text`; no modificará su valor ni la validación de Identity.
- La contraseña permanecerá oculta inicialmente.
- El control tendrá texto accesible para indicar su acción.
- Ocultar enlaces según el rol será únicamente una ayuda visual; los controladores conservarán su autorización como protección real.
- Ningún cambio visual alterará la persistencia de datos ni las reglas actuales de los CRUD.

## Manejo de errores

- Los mensajes de validación de formularios continuarán mostrándose junto a sus campos.
- Los mensajes `TempData` de éxito y error tendrán estilos diferenciados.
- Los estados vacíos de los listados se mostrarán con un mensaje claro.
- La navegación móvil no deberá bloquear el acceso al contenido si JavaScript no está disponible.

## Secuencia de implementación

1. Crear las variables y componentes base en CSS.
2. Renovar la plantilla general y la navegación por roles.
3. Agregar el control reutilizable de visibilidad de contraseña.
4. Renovar la página de inicio.
5. Aplicar el diseño a Categorías.
6. Aplicar el mismo patrón a Productos y Clientes.
7. Validar escritorio, pantalla pequeña, roles y CRUD.

## Criterios de aceptación

- La aplicación conserva la compilación sin errores.
- Administrador y Vendedor siguen viendo únicamente sus opciones autorizadas.
- El inicio de sesión funciona y permite mostrar u ocultar la contraseña.
- Los tres CRUD mantienen creación, consulta, edición y eliminación según sus reglas actuales.
- Los filtros, paginación, desplegables y mensajes existentes siguen funcionando.
- La interfaz utiliza consistentemente la paleta aprobada.
- La navegación y las vistas principales son utilizables en escritorio y en pantalla pequeña.

## Fuera de alcance

- Cambiar la lógica de negocio actual.
- Implementar todavía el módulo de ventas.
- Instalar un framework frontend adicional.
- Agregar animaciones complejas o un tema oscuro completo.
- Rediseñar internamente las páginas de administración de Identity que no forman parte del inicio de sesión.
