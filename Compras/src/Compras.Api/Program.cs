using System.Text;
using Compras.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                // Aquí puedes agregar más detalles para depuración
                Console.WriteLine("Authentication failed: " + context.Exception.Message);
                return Task.CompletedTask;
            },
            OnChallenge = context =>
            {
                Console.WriteLine("Challenge triggered: " + context.Error);
                return Task.CompletedTask;
            }
        };

        var key = Encoding.UTF8.GetBytes(builder.Configuration["JWT:JWTKey"] ??
                                         throw new InvalidOperationException("JWT key not configured."));


        //options.Authority = "https://localhost:7225/"; // La URL base de tu API de Identity
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "https://localhost:7225/", // El Issuer configurado en tu API de Identity
            ValidateAudience = true,
            ValidAudience = "https://localhost:7179/", // La Audience configurada en tu API de Identity
            ValidateLifetime = true, // Opcional, pero recomendado
            ValidateIssuerSigningKey = true, // Valida la clave de firma
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

//Registering services
builder.Services.AddScoped<IPersonService, PersonService>();

builder.Services.AddAuthorization();
builder.Services.AddHttpClient<PersonService>();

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
