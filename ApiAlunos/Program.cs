using ApiAlunos;

    
var builder = WebApplication.CreateBuilder(args);

builder.ConfigureServices();

var app = builder.Build();

app.ConfigurePipeLine();

app.Run();
