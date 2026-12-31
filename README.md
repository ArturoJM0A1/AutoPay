# AutoPay

Panel de administración de pagos recurrentes construido con **ASP.NET Core Blazor Web App**, **C#** y **.NET 11**. La interfaz toma como referencia el dashboard glassmorphism proporcionado para el proyecto.

## Tecnologías

- .NET 11 SDK.
- ASP.NET Core Blazor Web App.
- Razor Components (.razor) para la interfaz.
- Modo de renderizado **Interactive Server**.
- CSS personalizado y diseño adaptable a escritorio y móvil.
- Persistencia local mediante JSON.
- GitHub Actions para restauración y compilación automática.

## ¿Qué es Blazor?

Blazor es un framework de interfaz web de ASP.NET Core que permite construir componentes web con **C# y Razor**, en lugar de implementar toda la lógica de interacción en JavaScript. Un componente Razor combina marcado HTML, directivas Razor y código C#.

Blazor ofrece distintos modos de renderizado. Este proyecto utiliza **Interactive Server**: los componentes se renderizan y ejecutan en el servidor ASP.NET Core, mientras que los eventos del usuario y las actualizaciones de la interfaz se transmiten al navegador mediante una conexión en tiempo real de SignalR. Por eso la aplicación debe permanecer ejecutándose en el servidor mientras se utiliza.

Documentación oficial:
- [Blazor: modos de renderizado](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0)
- [Blazor: modelos de alojamiento](https://learn.microsoft.com/aspnet/core/blazor/hosting-models?view=aspnetcore-11.0)

## Cómo se utiliza Blazor en AutoPay

### 1. Punto de entrada y servicios

En AutoPay/Program.cs se registran los componentes Razor y el soporte de interactividad del servidor:

```csharp
builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();
```

Después se publica la aplicación y se habilita el modo Interactive Server:

```csharp
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
```

En ese mismo archivo se registra PaymentStore en el contenedor de inyección de dependencias. Las páginas reciben el servicio con @inject PaymentStore Store.

### 2. Componentes Razor

La interfaz está dividida en componentes .razor:

- Components/App.razor: documento HTML principal, hojas de estilo y carga del runtime de Blazor.
- Components/Routes.razor: enrutamiento entre páginas.
- Components/Layout/MainLayout.razor: estructura compartida, navegación y perfil del usuario.
- Components/Pages/Home.razor: dashboard.
- Components/Pages/Payments.razor: alta y administración de pagos programados.
- Components/Pages/Transactions.razor: historial de movimientos.
- Components/Pages/Customers.razor: cuentas de clientes.
- Components/Pages/Settings.razor: preferencias y proveedores.

Las rutas se declaran con @page. Los enlaces de navegación usan NavLink. Los botones usan eventos como @onclick, y los formularios utilizan EditForm, validación de datos y componentes como InputText, InputNumber, InputSelect e InputDate.

### 3. Interactividad global

En Components/App.razor, el componente de rutas se establece en modo interactivo:

```razor
<Routes @rendermode="InteractiveServer" />
```

Esto habilita la interactividad para las páginas que se muestran dentro del enrutador. Los eventos C# actualizan el estado de los componentes y Blazor envía los cambios de interfaz al navegador.

### 4. Modelos y persistencia

- Models/AppModels.cs define los modelos de pagos, métodos, transacciones, clientes, métricas y configuración.
- Services/PaymentStore.cs concentra las operaciones de lectura y modificación de datos.
- Los datos se guardan en AutoPay/App_Data/autopay-store.json, archivo que se crea al ejecutar la aplicación por primera vez.
- wwwroot/css/app.css contiene los estilos, distribución responsive, colores, tarjetas y efectos visuales.

El almacén JSON es una implementación sencilla para desarrollo y demostración; no sustituye una base de datos multiusuario en producción.

## Instalación en Windows

### 1. Instalar .NET 11

Blazor no se instala como una aplicación independiente. Las plantillas y herramientas de Blazor vienen con el **SDK de .NET**.

1. Abre la página oficial: [Descargar .NET 11](https://dotnet.microsoft.com/download/dotnet/11.0).
2. En la sección **SDK 11.0.x**, descarga el instalador de Windows correspondiente a tu equipo (normalmente x64).
3. Ejecuta el instalador y termina la instalación.
4. Cierra y vuelve a abrir PowerShell o la terminal para actualizar el entorno.

Para desarrollar y compilar se necesita el **SDK**, no solamente el runtime. El SDK incluye las herramientas de compilación y los runtimes necesarios para ejecutar aplicaciones ASP.NET Core.

### 2. Comprobar la instalación

Abre PowerShell y ejecuta:

```powershell
dotnet --info
dotnet --list-sdks
dotnet --list-runtimes
```

Debes tener un SDK 11.0.x. Para ejecutar una aplicación ASP.NET Core con despliegue dependiente del framework, la lista de runtimes debe incluir versiones 11.0.x de:

- Microsoft.NETCore.App
- Microsoft.AspNetCore.App

Si solo aparece Microsoft.NETCore.App, instala el SDK de .NET 11 desde la página oficial anterior o el ASP.NET Core Runtime 11 si únicamente necesitas ejecutar una publicación ya compilada.

### 3. Descargar el proyecto

Si todavía no tienes una copia local:

```powershell
git clone https://github.com/ArturoJM0A1/AutoPay.git
cd AutoPay
```

Si ya habías clonado el repositorio, entra a su carpeta y actualiza los cambios:

```powershell
git pull origin main
```

### 4. Restaurar, compilar y ejecutar

Desde la carpeta raíz del repositorio:

```powershell
dotnet restore AutoPay/AutoPay.csproj
dotnet build AutoPay/AutoPay.csproj
dotnet run --project AutoPay/AutoPay.csproj
```

La terminal mostrará las direcciones locales de la aplicación. Abre la dirección HTTPS o HTTP que aparezca en el mensaje Now listening on.

Para desarrollo con recarga automática:

```powershell
dotnet watch --project AutoPay/AutoPay.csproj
```

Detén el servidor con Ctrl+C.

## Interfaces por categoría\n\nEl resumen general (`/`) muestra la vista **Todas**. Cada categoría cuenta con una pantalla independiente, con su propio encabezado, indicadores, gráfica, registro de pagos y acceso directo a la creación de compromisos:\n\n| Interfaz | Ruta |\n|---|---|\n| Todas | `/` |\n| Nómina | `/categorias/nomina` |\n| Herramientas | `/categorias/herramientas` |\n| Software | `/categorias/software` |\n| Promoción | `/categorias/promocion` |\n| Renta | `/categorias/renta` |\n| Aprendizaje | `/categorias/aprendizaje` |\n\nLa navegación conserva claves internas estables (`Salary`, `Tools`, `Software`, `Promotion`, `Rent`, `Learning`) para no romper los datos guardados. Los nombres, estados, frecuencias, mensajes y fechas se presentan en español de México (`es-MX`).\n\n## Funcionalidades incluidas

- **Dashboard:** balance, beneficio mensual, pagos mensuales, calendario interactivo, filtros por categoría, selección de plan, proveedores y próximos pagos.
- **Payments:** crear pagos programados, buscar, filtrar, marcar como pagados o cancelar.
- **Transactions:** historial consultable de movimientos, importes, referencias y estados.
- **Customers:** tarjetas de clientes y cambio entre estado activo y pausado.
- **Settings:** nombre del espacio de trabajo, correo, divisa, notificaciones, aprobación manual y activación de proveedores.

## Datos y límites de integración financiera

La primera ejecución carga datos de demostración ficticios. Los cambios se guardan localmente en AutoPay/App_Data/autopay-store.json; el archivo se crea durante la ejecución y está excluido del repositorio.

**AutoPay no se conecta actualmente a bancos, redes de tarjetas, Wise, Dropbox ni a otro procesador de pagos. No realiza cargos ni transferencias reales.** La acción de marcar un pago como pagado solo cambia el registro local y genera un movimiento interno de demostración.

Antes de utilizar la aplicación en producción se requiere, como mínimo, sustituir el almacenamiento JSON por una base de datos, implementar autenticación y autorización, separar los datos por usuario o empresa, gestionar secretos, registrar auditoría e integrar proveedores de pago mediante APIs y webhooks verificados. No almacenes datos completos de tarjetas en esta aplicación.

## Estructura del proyecto

```text
AutoPay/
  Components/
    Layout/
      MainLayout.razor
    Pages/
      Home.razor
      Payments.razor
      Transactions.razor
      Customers.razor
      Settings.razor
    App.razor
    Routes.razor
    _Imports.razor
  Models/
    AppModels.cs
  Services/
    PaymentStore.cs
  wwwroot/
    css/
      app.css
  AutoPay.csproj
  Program.cs
  appsettings.json
.github/
  workflows/
    dotnet.yml
```

## Integración continua

GitHub Actions ejecuta dotnet restore y dotnet build con el SDK .NET 11 en cada actualización de la rama main y en las solicitudes de integración dirigidas a esa rama.
