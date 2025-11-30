using TaskManagementApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// ITaskService arayüzü istendiðinde, TaskService sýnýfýnýn bir örneðini kullan.
// AddSingleton, uygulama çalýþtýðý sürece TaskService'in sadece tek bir örneðini oluþturur. 
// Bellekte Task'larý tuttuðumuz için, bu örnek tüm istekler arasýnda paylaþýlmalýdýr.
builder.Services.AddSingleton<ITaskService, TaskManagementApi.Services.TaskService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
