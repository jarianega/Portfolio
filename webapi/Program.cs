using static System.Collections.Specialized.BitVector32;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseDefaultFiles();
    app.UseStaticFiles();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();

//Skal indeholde:
//• En(b)log - sektion, hvor du kan poste det du arbejder med
//• Læringsplan, hvor man kan se, hvad du har tænkt at arbejde med de næste to uger (se figuren nedenfor)
//• En liste/side over dine læringsmål – disse kommer vi tilbage til senere.
//• En litteraturliste over den litteratur du har brugt gennem semesteret.