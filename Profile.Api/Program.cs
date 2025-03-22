using Common.Authentication;
using Profile.Data.DbContext;
using Profile.Data.Extensions;
using Profile.UseCases.Extensions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddIdentityServices(builder.Environment.IsDevelopment());
builder.Services.AddAutoMapper(typeof(Program), typeof(Profile.Data.Extensions.IServiceCollectionExtension),
    typeof(Profile.UseCases.Extensions.IServiceCollectionExtension));
builder.Services
    .AddData(builder.Configuration, builder.Environment.IsDevelopment())
    .AddLogic();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
}

app.MapControllers();

app.Run();