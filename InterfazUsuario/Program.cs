using Dominio;
using Gestores;
using Gestores.Interfaces;
using Controllers;
using ApexCharts;
using DataAccess;
using DataAccess.InterfacesRepositorios;
using DataAccess.Repositorios.RepositoriosBaseDeDatos;
using Blazored.LocalStorage;
using InterfazUsuario.Components;
using InterfazUsuario.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSignalR(e => {
    e.MaximumReceiveMessageSize = 1024 * 400;
});

builder.Services.AddDbContextFactory<SqlContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        providerOptions => providerOptions.EnableRetryOnFailure()
    ));

builder.Services.AddScoped<IRepositorio<Usuario>, RepositorioUsuarioDb>();
builder.Services.AddScoped<IRepositorio<Recurso>, RepositorioRecursoDb>();
builder.Services.AddScoped<IRepositorio<Proyecto>, RepositorioProyectoDb>();

builder.Services.AddScoped<RepositorioTareaDb>();
builder.Services.AddScoped<IRepositorioTareas>(
    sp => sp.GetRequiredService<RepositorioTareaDb>()
    );
builder.Services.AddScoped <IRepositorio<Tarea>>(
    sp => sp.GetRequiredService<RepositorioTareaDb>()
    );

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
builder.Services.AddScoped<Mapper>();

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