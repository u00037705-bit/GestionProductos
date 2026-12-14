using GestionProductos.Api.Servicios;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();
// Un solo servicio para toda la aplicación: los productos viven en memoria
builder.Services.AddSingleton<IProductoServicio, ProductoServicio>();
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();