using Dominio;
using Gestores;
using Gestores.Interfaces;
using ApexCharts;
using DataAccess;
using DataAccess.InterfacesRepositorios;
using DataAccess.Repositorios;
using InterfazUsuario.Components;
using InterfazUsuario.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<IRepositorio<Usuario>, RepositorioEnMemoria<Usuario>>();
builder.Services.AddSingleton<IRepositorio<Recurso>, RepositorioEnMemoria<Recurso>>();
builder.Services.AddSingleton<IRepositorio<Proyecto>, RepositorioEnMemoria<Proyecto>>();

builder.Services.AddScoped<IGestorRecursos, GestorRecursos>();
builder.Services.AddScoped<IGestorProyectos, GestorProyectos>();
builder.Services.AddSingleton<IGestorUsuarios, GestorUsuarios>();

builder.Services.AddSingleton<LogicaSesion>();

builder.Services.AddApexCharts();

builder.Services.AddAutoMapper(typeof(Mapper).Assembly);

builder.Services.AddDbContextFactory<SqlContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        providerOptions => providerOptions.EnableRetryOnFailure()
    ));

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