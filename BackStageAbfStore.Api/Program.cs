using BackStageAbfStore.Api.Context.Seed;
using BackStageAbfStore.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.DbContextSetupExtension(builder);
builder.Services.SetupDiExtension();
builder.Services.AddExceptionHandler<CustomExceptionHandler>();

await LoggingExtension.SetupSerilogExtension(builder, "BackStageAbfStoreApi");

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.SetupCorsExtension();


var app = builder.Build();

await BrandSeed.SeedAsync(app.Services);
await ProductSeed.SeedAsync(app.Services);

if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Docker"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("BackStagePolicy");
app.UseHttpsRedirection();

app.MapControllers();

app.Run();