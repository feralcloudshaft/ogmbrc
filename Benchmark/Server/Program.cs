// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

var app = builder.Build();
app.UseWebSockets();
app.UseAuthorization();
app.MapControllers();

Console.WriteLine("Starting");
app.Run();
