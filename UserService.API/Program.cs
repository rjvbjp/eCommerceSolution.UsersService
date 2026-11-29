using UserService.API.Middlewares;
using UserService.Core;
using UserService.Core.Mappers;
using UserService.Infrastructure;
using FluentValidation.AspNetCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);


// Add Infrastructure Services
builder.Services.AddInfrastructure();
// Add Core Services
builder.Services.AddCore();

//Add Controllers to the Services collection
builder.Services.AddControllers().AddJsonOptions(options => {
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddAutoMapper(c=>c.AddMaps(typeof(ApplicationUserMappingProfile).Assembly));
builder.Services.AddFluentValidationAutoValidation();

// Add API explorer services
builder.Services.AddEndpointsApiExplorer();
// Add swagger generation services to create swagger specification
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.WithOrigins("http://localhost:4200")
                    .AllowAnyMethod()
                    .AllowAnyHeader();

    });

});


var app = builder.Build();

app.UseExceptionHandlingMiddleware();

app.UseRouting();

app.UseSwagger(); // Add endpoints that can serve the swagger.json 
app.UseSwaggerUI(); // Add swagger UI to test the endpoints

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
