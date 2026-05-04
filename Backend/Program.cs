var builder = WebApplication.CreateBuilder(args);

// 1. CORS Ayarý (Arayüzün baðlanabilmesi için)
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAll", policy =>
        policy.SetIsOriginAllowed(origin => true)
              .AllowAnyMethod()
              .AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 2. Web Arayüzü (wwwroot) Ayarlarý
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();