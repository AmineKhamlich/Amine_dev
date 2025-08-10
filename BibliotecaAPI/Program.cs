using AutoMapper;
using BibliotecaAPI;
using BibliotecaAPI.Controllers;
using BibliotecaAPI.Utilidades;
using BibliotecaAPI.Datos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// area de servicios

// Cambia typeof(Program).Assembly por typeof(Program) para registrar los perfiles de AutoMapper en el ensamblado actual
builder.Services.AddAutoMapper(typeof(Program)); // Agrega AutoMapper para mapear entidades a DTOs

builder.Services.AddControllers().AddNewtonsoftJson(); // Agrega soporte para controladores y Newtonsoft.Json
//builder.Services.AddControllers().AddJsonOptions(options =>
//options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles); // Agrega soporte para controladores

// Configura el contexto de la base de datos
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Fin de area de servicios

//---------------------------------------------------------------------------------------------------

// area de middlewares

app.MapControllers(); // Mapea los controladores a la aplicaci�n


//app.MapGet("/", () => "Hello World!"); esto es un endpoint simple que devuelve un texto plano

// fin de area de middlewares

//---------------------------------------------------------------------------------------------------

app.Run();

//var valoresContoller = new ValoresController(); // Crea una instancia del controlador ValoresController