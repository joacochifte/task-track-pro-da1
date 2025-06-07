using Dominio;
using Dominio.InterfacesRepositorios;
using Gestores;
using Gestores.Interfaces;
using Gestores.Repositorios;
using Controllers;
using ApexCharts;
using Blazored.LocalStorage;
using InterfazUsuario.Components;
using InterfazUsuario.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSignalR(e => {
    e.MaximumReceiveMessageSize = 1024 * 400;
});

builder.Services.AddSingleton<IRepositorio<Usuario>, RepositorioEnMemoria<Usuario>>();
builder.Services.AddSingleton<IRepositorio<Recurso>, RepositorioEnMemoria<Recurso>>();
builder.Services.AddSingleton<IRepositorio<Proyecto>, RepositorioEnMemoria<Proyecto>>();

builder.Services.AddScoped<IGestorRecursos, GestorRecursos>();
builder.Services.AddScoped<IGestorProyectos, GestorProyectos>();
builder.Services.AddScoped<IGestorTareas, GestorTareas>();
builder.Services.AddScoped<IGestorUsuarios, GestorUsuarios>();

builder.Services.AddScoped<ControllerGestorUsuarios>();
builder.Services.AddScoped<ControllerGestorProyectos>();
builder.Services.AddScoped<ControllerGestorRecursos>();
builder.Services.AddScoped<ControllerGestorTareas>();

builder.Services.AddBlazoredLocalStorage();
builder.Services.AddScoped<LogicaSesion>();

builder.Services.AddApexCharts();

builder.Services.AddAutoMapper(typeof(Mapper).Assembly);

builder.Logging.AddFilter("Microsoft.AspNetCore.Components.Server.Circuits.RemoteNavigationManager", LogLevel.Critical);
builder.Logging.AddFilter("Microsoft.AspNetCore.Components.Server.Circuits.CircuitHost", LogLevel.Critical);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();