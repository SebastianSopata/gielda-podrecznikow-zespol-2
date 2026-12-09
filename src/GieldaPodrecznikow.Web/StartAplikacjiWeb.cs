using GieldaPodrecznikow.Shared.Serwisy;
using GieldaPodrecznikow.Shared.Strony;
using GieldaPodrecznikow.Web.KomponentyWeb;

// Start aplikacji webowej Blazor
var builder = WebApplication.CreateBuilder(args);

// Dodajemy obsługę interaktywnych komponentów po stronie serwera
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Serwis z danymi trzymany w pamięci (jako Singleton, żeby po przejściu na inną podstronę nie gubić sesji i dodanych książek)
builder.Services.AddSingleton<ISerwisGieldy, SerwisGieldy>();

var app = builder.Build();

// Konfiguracja błędów w trybie produkcyjnym
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/nie-znaleziono");
app.UseAntiforgery();

// Podpięcie plików z wwwroot (CSS, ikona) oraz stron z projektu Shared
app.MapStaticAssets();
app.MapRazorComponents<GlownyDokumentHtml>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(StronaGlownaRynek).Assembly);

app.Run();

public partial class StartAplikacjiWeb;
