# NexoStock Frontend Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Renovar NexoStock con una interfaz tecnológica, adaptable y accesible sin alterar la lógica existente.

**Architecture:** ASP.NET Core MVC, Razor, Bootstrap e Identity se conservan. `site.css` concentrará el sistema visual, `site.js` contendrá solo el menú móvil y la visibilidad de contraseñas, y las vistas compartirán clases semánticas.

**Tech Stack:** ASP.NET Core MVC .NET 10, Razor, Bootstrap 5, CSS y JavaScript sin dependencias adicionales.

## Global Constraints

- Colores: `#0B0F17`, `#1E293B`, `#FFFFFF`, `#2563EB`, `#7C3AED` y `#06B6D4`.
- Degradados azul-morado y morado-cian únicamente como acentos.
- Tablas y formularios con fondos claros.
- No cambiar controladores, modelos, base de datos, autorización ni reglas de negocio.
- No instalar paquetes ni bibliotecas de iconos.
- Conservar validación, filtros, paginación, desplegables y mensajes `TempData`.
- La contraseña debe iniciar oculta.

---

### Task 1: Crear el sistema visual base

**Files:**
- Modify: `NexoStock/wwwroot/css/site.css`

**Interfaces:**
- Consumes: Bootstrap existente.
- Produces: variables `--nexo-*` y clases reutilizables para tarjetas, encabezados, tablas, estados y acciones.

- [ ] **Step 1: Verificar la línea base**

```powershell
dotnet build .\NexoStock\NexoStock.csproj
```

Expected: cero errores.

- [ ] **Step 2: Reemplazar `site.css` con los tokens base**

```css
:root {
    --nexo-black: #0B0F17;
    --nexo-carbon: #1E293B;
    --nexo-white: #FFFFFF;
    --nexo-blue: #2563EB;
    --nexo-purple: #7C3AED;
    --nexo-cyan: #06B6D4;
    --nexo-bg: #F4F7FB;
    --nexo-text: #172033;
    --nexo-muted: #64748B;
    --nexo-border: #E2E8F0;
    --nexo-gradient: linear-gradient(135deg, #2563EB, #7C3AED);
    --nexo-gradient-alt: linear-gradient(135deg, #7C3AED, #06B6D4);
    --nexo-sidebar-width: 260px;
}

html { font-size: 14px; min-height: 100%; }
@media (min-width: 768px) { html { font-size: 16px; } }

body {
    min-height: 100vh;
    margin: 0;
    background: var(--nexo-bg);
    color: var(--nexo-text);
}

.content-card {
    background: var(--nexo-white);
    border: 1px solid var(--nexo-border);
    border-radius: 1rem;
    box-shadow: 0 12px 30px rgba(15, 23, 42, .06);
}

.page-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    gap: 1rem;
    margin-bottom: 1.5rem;
}

.page-title { margin: 0; font-weight: 700; }
.page-subtitle { margin: .35rem 0 0; color: var(--nexo-muted); }
.btn-primary { border: 0; background: var(--nexo-gradient); }
.btn-primary:hover, .btn-primary:focus { background: var(--nexo-gradient-alt); }
.table { margin-bottom: 0; }
.table thead th { color: var(--nexo-muted); background: #F8FAFC; }
.status-badge { padding: .3rem .65rem; border-radius: 999px; font-size: .78rem; font-weight: 700; }
.status-active { color: #067647; background: #ECFDF3; }
.status-inactive { color: #B42318; background: #FEF3F2; }
.action-link { margin-right: .5rem; font-weight: 600; text-decoration: none; }
```

- [ ] **Step 3: Compilar y registrar**

```powershell
dotnet build .\NexoStock\NexoStock.csproj
git add NexoStock/wwwroot/css/site.css
git commit -m "style: crear sistema visual de NexoStock"
```

---

### Task 2: Crear la navegación general

**Files:**
- Modify: `NexoStock/Views/Shared/_Layout.cshtml`
- Modify: `NexoStock/Views/Shared/_LoginPartial.cshtml`
- Modify: `NexoStock/wwwroot/css/site.css`

**Interfaces:**
- Consumes: `User.Identity` y roles `Administrador`/`Vendedor`.
- Produces: barra lateral, barra superior y navegación adaptable.

- [ ] **Step 1: Sustituir el cuerpo de `_Layout.cshtml`**

Conservar `<head>` y scripts; el cuerpo será:

```cshtml
<body>
    <div class="app-shell">
        <aside class="sidebar" id="sidebar">
            <a class="sidebar-brand" asp-controller="Home" asp-action="Index">
                <span class="brand-mark">N</span><span>NexoStock</span>
            </a>
            <nav class="sidebar-nav" aria-label="Navegación principal">
                <a class="sidebar-link" asp-controller="Home" asp-action="Index">Inicio</a>
                @if (User.Identity?.IsAuthenticated == true)
                {
                    <a class="sidebar-link" asp-controller="Productos" asp-action="Index">Productos</a>
                    <a class="sidebar-link" asp-controller="Clientes" asp-action="Index">Clientes</a>
                    @if (User.IsInRole("Administrador"))
                    {
                        <a class="sidebar-link" asp-controller="Categorias" asp-action="Index">Categorías</a>
                    }
                }
            </nav>
        </aside>
        <div class="app-main">
            <header class="topbar">
                <button class="mobile-menu-button" type="button"
                        data-sidebar-toggle aria-controls="sidebar" aria-expanded="false">
                    Menú
                </button>
                <partial name="_LoginPartial" />
            </header>
            <main class="main-content" role="main">@RenderBody()</main>
        </div>
    </div>
    <script src="~/lib/jquery/dist/jquery.min.js"></script>
    <script src="~/lib/bootstrap/dist/js/bootstrap.bundle.min.js"></script>
    <script src="~/js/site.js" asp-append-version="true"></script>
    @await RenderSectionAsync("Scripts", required: false)
</body>
```

No agregar Ventas todavía porque el controlador no existe.

- [ ] **Step 2: Renovar `_LoginPartial.cshtml`**

Conservar los `@using`, `@inject` y usar:

```cshtml
<div class="session-area">
    @if (SignInManager.IsSignedIn(User))
    {
        <a class="session-user" asp-area="Identity" asp-page="/Account/Manage/Index">
            <span class="session-avatar">@User.Identity?.Name?.Substring(0, 1).ToUpper()</span>
            <span class="session-copy">
                <strong>@User.Identity?.Name</strong>
                <small>@(User.IsInRole("Administrador") ? "Administrador" : "Vendedor")</small>
            </span>
        </a>
        <form asp-area="Identity" asp-page="/Account/Logout"
              asp-route-returnUrl="@Url.Action("Index", "Home", new { area = "" })">
            <button type="submit" class="btn btn-outline-secondary btn-sm">Cerrar sesión</button>
        </form>
    }
    else
    {
        <a class="btn btn-primary btn-sm" asp-area="Identity"
           asp-page="/Account/Login">Iniciar sesión</a>
    }
</div>
```

- [ ] **Step 3: Agregar los estilos de navegación**

```css
.sidebar {
    position: fixed; inset: 0 auto 0 0; z-index: 1040;
    width: var(--nexo-sidebar-width); padding: 1.5rem 1rem;
    color: white; background: var(--nexo-black);
}
.sidebar-brand { display: flex; align-items: center; gap: .75rem; margin-bottom: 2rem; color: white; font-size: 1.3rem; font-weight: 800; text-decoration: none; }
.brand-mark { display: grid; place-items: center; width: 2.3rem; height: 2.3rem; border-radius: .75rem; background: var(--nexo-gradient); }
.sidebar-nav { display: grid; gap: .45rem; }
.sidebar-link { padding: .75rem 1rem; border-radius: .75rem; color: #CBD5E1; text-decoration: none; }
.sidebar-link:hover { color: white; background: rgba(37, 99, 235, .18); }
.app-main { min-height: 100vh; margin-left: var(--nexo-sidebar-width); }
.topbar { min-height: 72px; display: flex; justify-content: flex-end; align-items: center; padding: .75rem 2rem; background: white; border-bottom: 1px solid var(--nexo-border); }
.main-content { padding: 2rem; }
.session-area, .session-user { display: flex; align-items: center; gap: .65rem; }
.session-user { color: inherit; text-decoration: none; }
.session-avatar { display: grid; place-items: center; width: 2.3rem; height: 2.3rem; color: white; border-radius: 50%; background: var(--nexo-gradient-alt); }
.session-copy { display: grid; }
.session-copy small { color: var(--nexo-muted); }
.mobile-menu-button { display: none; }
@media (max-width: 767.98px) {
    .sidebar { transform: translateX(-100%); transition: transform .2s ease; }
    .sidebar.is-open { transform: translateX(0); }
    .app-main { margin-left: 0; }
    .topbar { justify-content: space-between; padding: .75rem 1rem; }
    .main-content { padding: 1rem; }
    .mobile-menu-button { display: inline-flex; }
    .session-copy { display: none; }
}
```

- [ ] **Step 4: Probar ambos roles y registrar**

Administrador debe ver Categorías; Vendedor no.

```powershell
dotnet build .\NexoStock\NexoStock.csproj
git add NexoStock/Views/Shared NexoStock/wwwroot/css/site.css
git commit -m "style: renovar navegación principal"
```

---

### Task 3: Mostrar contraseñas y controlar el menú móvil

**Files:**
- Modify: `NexoStock/wwwroot/js/site.js`
- Modify: `NexoStock/wwwroot/css/site.css`

**Interfaces:**
- Consumes: `input[type="password"]`, `[data-sidebar-toggle]` y `#sidebar`.
- Produces: `.password-field`, `.password-toggle` y `.is-open`.

- [ ] **Step 1: Reemplazar `site.js`**

```javascript
document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll('input[type="password"]').forEach((input) => {
        if (input.parentElement?.classList.contains("password-field")) return;

        const wrapper = document.createElement("div");
        wrapper.className = "password-field";
        input.parentNode.insertBefore(wrapper, input);
        wrapper.appendChild(input);

        const button = document.createElement("button");
        button.type = "button";
        button.className = "password-toggle";
        button.setAttribute("aria-label", "Mostrar contraseña");
        button.setAttribute("aria-pressed", "false");
        button.textContent = "◉";
        wrapper.appendChild(button);

        button.addEventListener("click", () => {
            const visible = input.type === "text";
            input.type = visible ? "password" : "text";
            button.setAttribute("aria-pressed", String(!visible));
            button.setAttribute("aria-label", visible ? "Mostrar contraseña" : "Ocultar contraseña");
        });
    });

    const menuButton = document.querySelector("[data-sidebar-toggle]");
    const sidebar = document.querySelector("#sidebar");
    menuButton?.addEventListener("click", () => {
        const open = sidebar?.classList.toggle("is-open") ?? false;
        menuButton.setAttribute("aria-expanded", String(open));
    });
});
```

- [ ] **Step 2: Añadir estilos**

```css
.password-field { position: relative; }
.password-field .form-control { padding-right: 3rem; }
.password-toggle { position: absolute; top: 50%; right: .7rem; width: 2rem; height: 2rem; border: 0; color: var(--nexo-muted); background: transparent; transform: translateY(-50%); }
.password-toggle:hover, .password-toggle:focus { color: var(--nexo-blue); }
```

- [ ] **Step 3: Verificar**

En `/Identity/Account/Login`, la contraseña inicia oculta, alterna sin perder su valor y el botón cambia su etiqueta accesible. A menos de 768 px, Menú abre/cierra la barra.

- [ ] **Step 4: Compilar y registrar**

```powershell
dotnet build .\NexoStock\NexoStock.csproj
git add NexoStock/wwwroot/js/site.js NexoStock/wwwroot/css/site.css
git commit -m "feat: agregar controles accesibles del frontend"
```

---

### Task 4: Renovar Inicio

**Files:**
- Modify: `NexoStock/Views/Home/Index.cshtml`
- Modify: `NexoStock/wwwroot/css/site.css`

**Interfaces:**
- Consumes: roles y enlaces actuales.
- Produces: `.hero-panel`, `.module-grid` y `.module-card`.

- [ ] **Step 1: Crear el encabezado**

```cshtml
<section class="hero-panel">
    <span class="hero-kicker">GESTIÓN COMERCIAL</span>
    <h1>Bienvenido a NexoStock</h1>
    <p>Controla productos, clientes e inventario desde un solo lugar.</p>
</section>
```

- [ ] **Step 2: Convertir los accesos en tarjetas**

Usar una `.module-grid`; cada módulo seguirá este patrón:

```cshtml
<article class="module-card">
    <span class="module-tag">Inventario</span>
    <h2>Productos</h2>
    <p>Consulta precios, categorías y stock disponible.</p>
    <a asp-controller="Productos" asp-action="Index" class="btn btn-primary">Abrir productos</a>
</article>
```

Crear textos equivalentes para Clientes y Categorías; Categorías permanece dentro de la condición Administrador.

- [ ] **Step 3: Añadir estilos**

```css
.hero-panel { padding: clamp(1.5rem, 4vw, 3rem); margin-bottom: 1.5rem; color: white; border-radius: 1.25rem; background: radial-gradient(circle at top right, rgba(6,182,212,.35), transparent 35%), var(--nexo-gradient); }
.hero-kicker { font-size: .78rem; font-weight: 800; letter-spacing: .12em; }
.module-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(230px, 1fr)); gap: 1rem; }
.module-card { padding: 1.5rem; background: white; border: 1px solid var(--nexo-border); border-radius: 1rem; box-shadow: 0 12px 30px rgba(15,23,42,.06); }
.module-tag { color: var(--nexo-purple); font-size: .78rem; font-weight: 800; }
.module-card h2 { margin-top: .5rem; font-size: 1.25rem; }
.module-card p { color: var(--nexo-muted); }
```

- [ ] **Step 4: Compilar y registrar**

```powershell
dotnet build .\NexoStock\NexoStock.csproj
git add NexoStock/Views/Home/Index.cshtml NexoStock/wwwroot/css/site.css
git commit -m "style: renovar panel de inicio"
```

---

### Task 5: Uniformar los listados

**Files:**
- Modify: `NexoStock/Views/Categorias/Index.cshtml`
- Modify: `NexoStock/Views/Productos/Index.cshtml`
- Modify: `NexoStock/Views/Clientes/Index.cshtml`

**Interfaces:**
- Consumes: modelos, `TempData`, filtros, paginación y roles.
- Produces: encabezados, tarjetas, tablas adaptables e insignias.

- [ ] **Step 1: Cambiar títulos y acciones**

Ejemplo:

```cshtml
<div class="page-header">
    <div>
        <h1 class="page-title">Categorías</h1>
        <p class="page-subtitle">Organiza el catálogo de productos.</p>
    </div>
    <a asp-action="Create" class="btn btn-primary">Nueva categoría</a>
</div>
```

Productos conserva Nuevo solo para Administrador; Clientes lo muestra a ambos roles.

- [ ] **Step 2: Envolver cada tabla**

En cada `Index.cshtml`, reemplazar la apertura `<table class="table">` por:

```cshtml
<section class="content-card p-3 p-md-4">
    <div class="table-responsive">
        <table class="table table-hover align-middle">
```

Inmediatamente después del `</table>` existente, agregar:

```cshtml
    </div>
</section>
```

En Productos, el formulario de filtros permanece antes de esta sección y la paginación permanece después.

- [ ] **Step 3: Representar el estado**

```cshtml
<span class="status-badge @(item.Activo ? "status-active" : "status-inactive")">
    @(item.Activo ? "Activo" : "Inactivo")
</span>
```

- [ ] **Step 4: Uniformar enlaces**

Detalles: `action-link text-primary`; Editar: `action-link text-warning`; Eliminar: `action-link text-danger`. Mantener las condiciones de rol actuales.

- [ ] **Step 5: Verificar y registrar**

Comprobar filtros y paginación de Productos y permisos de ambos roles.

```powershell
dotnet build .\NexoStock\NexoStock.csproj
git add NexoStock/Views/Categorias/Index.cshtml NexoStock/Views/Productos/Index.cshtml NexoStock/Views/Clientes/Index.cshtml
git commit -m "style: uniformar listados de mantenimiento"
```

---

### Task 6: Uniformar formularios, detalles y eliminaciones

**Files:**
- Modify: `NexoStock/Views/Categorias/{Create,Edit,Details,Delete}.cshtml`
- Modify: `NexoStock/Views/Productos/{Create,Edit,Details,Delete}.cshtml`
- Modify: `NexoStock/Views/Clientes/{Create,Edit,Details,Delete}.cshtml`
- Modify: `NexoStock/wwwroot/css/site.css`

**Interfaces:**
- Consumes: tag helpers, selectores y validaciones existentes.
- Produces: `.form-card`, `.details-list` y `.danger-panel`.

- [ ] **Step 1: Aplicar el patrón de formulario**

En cada Create y Edit, sustituir el título inglés por un `.page-header`. Por ejemplo, Categorías Create:

```cshtml
<div class="page-header">
    <div>
        <h1 class="page-title">Nueva categoría</h1>
        <p class="page-subtitle">Completa los datos solicitados.</p>
    </div>
</div>
```

Luego, reemplazar `<div class="row">` por `<div class="row content-card form-card p-3 p-md-4">`, cambiar `col-md-4` por `col-12`, cambiar `form-group` por `form-group mb-3`, traducir el valor del botón submit a `Guardar` y reemplazar el enlace final por:

```cshtml
<a asp-action="Index" class="btn btn-outline-secondary">Cancelar</a>
```

No modificar ningún `asp-for`, `asp-items`, bloque de validación ni identificador oculto. En Edit se conserva `asp-action="Edit"`.

- [ ] **Step 2: Aplicar el patrón de detalles**

Antes del `<dl class="row">` existente agregar:

```cshtml
<section class="content-card p-3 p-md-4">
```

Cambiar `<dl class="row">` por `<dl class="row details-list mb-0">`. Inmediatamente después de su `</dl>`, agregar:

```cshtml
    <a asp-action="Index" class="btn btn-outline-secondary mt-4">Volver</a>
</section>
```

Traducir el enlace Editar existente y agregarle `class="btn btn-primary"`, pero mostrarlo solo donde el rol actual ya lo permite.

- [ ] **Step 3: Aplicar el patrón de eliminación**

```cshtml
<div class="danger-panel mb-3">
    <strong>Esta acción requiere confirmación.</strong>
    <span>Revisa la información antes de eliminar el registro.</span>
</div>
```

Conservar el formulario POST y el antiforgery generados por scaffolding.

- [ ] **Step 4: Añadir estilos**

```css
.form-card { max-width: 760px; }
.form-card .form-group { margin-bottom: 1rem; }
.details-list dt { color: var(--nexo-muted); }
.details-list dd { font-weight: 600; }
.danger-panel { display: grid; gap: .25rem; padding: 1rem 1.25rem; color: #842029; border: 1px solid #F5C2C7; border-radius: .8rem; background: #F8D7DA; }
```

- [ ] **Step 5: Probar y registrar**

Crear, editar, consultar y eliminar registros permitidos. Comprobar duplicados, protección de categorías, selector de categoría y selector DNI/RUC.

```powershell
dotnet build .\NexoStock\NexoStock.csproj
git add NexoStock/Views NexoStock/wwwroot/css/site.css
git commit -m "style: renovar formularios y detalles"
```

---

### Task 7: Verificación integral

**Files:**
- Test: aplicación completa en navegador.

**Interfaces:**
- Consumes: Tasks 1-6.
- Produces: frontend listo para iniciar el módulo de ventas.

- [ ] **Step 1: Ejecutar compilación limpia**

```powershell
dotnet clean .\NexoStock\NexoStock.csproj
dotnet build .\NexoStock\NexoStock.csproj
```

Expected: cero errores.

- [ ] **Step 2: Verificar sesión**

- Login válido redirige al Inicio.
- El control muestra y oculta la contraseña.
- Usuario y rol aparecen en la barra superior.
- Cerrar sesión funciona.

- [ ] **Step 3: Verificar autorización**

- Administrador ve Categorías, Productos y Clientes.
- Vendedor no ve Categorías.
- Vendedor no ve acciones administrativas de Productos.
- Vendedor no ve Eliminar en Clientes.

- [ ] **Step 4: Verificar operación y adaptación**

- Los CRUD, filtros, paginación, validaciones y mensajes siguen funcionando.
- Las tablas pueden desplazarse horizontalmente en móvil.
- El menú lateral abre y cierra por debajo de 768 px.

- [ ] **Step 5: Revisar Git**

```powershell
git status
git log --oneline -7
```

Expected: árbol limpio y commits separados por bloque.
