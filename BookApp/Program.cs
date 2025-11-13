using BookApp.Data;
using BookApp.DTO_s;
using BookApp.IServces;
using BookApp.Models;
using BookApp.Repository;
using BookApp.Servces;
using BookApp.Services;
using BookApp.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Net.Http;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

//var connection = builder.Configuration.GetConnectionString("CadenaSQL");
//Console.WriteLine($"ConnectionString: {connection}");

// Add services to the container.

//Services
builder.Services.AddScoped<IComonServices<AutorDTO>, AutorServices>();
builder.Services.AddScoped<IComonServices<BookDTO>, BookServices>();
builder.Services.AddScoped<IComonServices<CategoriaDTO>, CategoriaServices>();
builder.Services.AddScoped<IComonServices<EditorialDTO>, EditorialServices>();
builder.Services.AddScoped<IComonServices<FormatoDTO>, FormatoServices>();
builder.Services.AddScoped<IComonServices<ImagenesDTO>,ImagenServices>();
builder.Services.AddScoped<IComonServices<ResumenDTO>, ResumenServices>();
builder.Services.AddScoped<IComonServices<UbicacionesDTO>, UbicacionesServices>();
builder.Services.AddScoped<IComonServices<PersonDTO>, PersonServices>();

//Validators
builder.Services.AddScoped<IValidator<BookDTO>,BookInserValidation>();

//Repository
builder.Services.AddScoped<Irepository<BaAutors>,AutorRepository>();
builder.Services.AddScoped<Irepository<BaBooks>, BookRepository>();
builder.Services.AddScoped<Irepository<BaCategoria>, CategoriaRepository>();
builder.Services.AddScoped<Irepository<BaEditoriales>,EditorialesRepository>();
builder.Services.AddScoped<Irepository<BaFormato>, FormatoRepository>();
builder.Services.AddScoped<Irepository<BaImagenes>,ImagenesRepository>();
builder.Services.AddScoped<Irepository<BaResumen>, ResumenRepository>();
builder.Services.AddScoped<Irepository<BaUbicaciones>,UbicacionesRepository>();
builder.Services.AddScoped<Irepository<BaUser>, UserRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

//code generator
builder.Services.AddScoped(typeof(ICodeGenerator<>), typeof(CodeGenerator<>));

builder.Services.AddScoped<IComonServices<UserDTO>, UserServices>();

builder.Services.AddDbContext<BookDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("CadenaSQL")), ServiceLifetime.Scoped);

//primera parte
var key = builder.Configuration["ApiSetting:Secreta"];
builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key)),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});



builder.Services.AddControllers().AddNewtonsoftJson();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//segunda parte

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description =
        "Autenticación JWT usando el esquema Bearer. \r\n\r\n " +
        "Ingresa la palabra 'Bearer' seguida de un [espacio] y despues su token en el campo de abajo \r\n\r\n" +
        "Ejemplo: \"Bearer tkdknkdllskd\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Scheme = "Bearer"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header
            },
            new List<string>()
        }
    });
});

var app = builder.Build();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
