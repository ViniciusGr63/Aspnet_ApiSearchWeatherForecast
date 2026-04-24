var builder = WebApplication.CreateBuilder(args);

// Adiciona o HttpClient para usar na nossa rota de clima
builder.Services.AddHttpClient();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Sua nova rota de clima
app.MapGet("/clima/{cidade}", async (string cidade, IHttpClientFactory clientFactory, IConfiguration config) =>
{
    var apiKey = config["WeatherApiKey"];
    var client = clientFactory.CreateClient();
    var url = $"https://api.openweathermap.org/data/2.5/weather?q={cidade}&appid={apiKey}&units=metric";
    
    var response = await client.GetAsync(url);
    var erroDetalhado = await response.Content.ReadAsStringAsync();
    if (!response.IsSuccessStatusCode)
        //return Results.Problem("Não foi possível buscar o clima.");
        
        return Results.BadRequest($"Erro da API externa: {erroDetalhado}");

    var dados = await response.Content.ReadFromJsonAsync<object>();
    return Results.Ok(dados);
})
.WithName("GetClima");

app.Run();