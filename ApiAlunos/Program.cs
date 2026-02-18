using ApiAlunos;

    
var builder = WebApplication.CreateBuilder(args);

builder.ConfigureServices();

var app = builder.Build();

if (app.Environment.IsDevelopment()) {
    await app.SeedIdentityAsync();
}

app.ConfigurePipeLine();

app.Run();