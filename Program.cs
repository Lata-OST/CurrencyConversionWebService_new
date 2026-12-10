var builder = WebApplication.CreateBuilder(args);

// Read exchange rate from appsettings.json
decimal exchangeRate = builder.Configuration
    .GetValue<decimal>("CurrencySettings:InrPerUsd");

var app = builder.Build();

// Currency conversion endpoint
app.MapGet("/api/currency/convert", (
    decimal? inr,
    ILogger<Program> logger) =>
{
    // Validate input
    if (inr == null || inr <= 0)
    {
        logger.LogWarning(
            "Invalid conversion request. INR amount: {Amount}",
            inr);

        return Results.BadRequest(new
        {
            success = false,
            message = "Please enter a valid INR amount greater than zero."
        });
    }

    if (exchangeRate <= 0)
    {
        logger.LogError("Invalid exchange rate configuration.");

        return Results.Problem(
            "Currency exchange rate is not configured correctly.");
    }

    // Perform currency conversion
    decimal usd = Math.Round(
        inr.Value / exchangeRate, 2);

    // Log request and response
    logger.LogInformation(
        "Conversion request: INR {INR}, USD {USD}",
        inr.Value, usd);

    // Return JSON response
    return Results.Ok(new
    {
        success = true,
        inputCurrency = "INR",
        inputAmount = inr.Value,
        outputCurrency = "USD",
        convertedAmount = usd,
        exchangeRate = exchangeRate,
        message = "Currency conversion successful."
    });
});

// Read the port assigned by the deployment platform
var port = Environment.GetEnvironmentVariable("PORT");

if (!string.IsNullOrEmpty(port))
{
    app.Urls.Add($"http://0.0.0.0:{port}");
}

app.Run();
