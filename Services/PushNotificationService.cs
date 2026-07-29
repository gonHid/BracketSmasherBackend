using System.Text;
using System.Text.Json;
using BracketSmasherBackend.Models;

namespace BracketSmasherBackend.Services;

public class PushNotificationService
{
    private readonly HttpClient _http;
    private readonly ILogger<PushNotificationService> _logger;


    public PushNotificationService(
        HttpClient http,
        ILogger<PushNotificationService> logger)
    {
        _http = http;
        _logger = logger;
    }


    public async Task SendMatchNotificationAsync(
        Device device,
        CancellationToken cancellationToken)
    {
        if (!device.PushToken.StartsWith("ExponentPushToken"))
        {
            _logger.LogWarning(
                "Token inválido para Player {Player}",
                device.PlayerId);

            return;
        }


        var payload = new
        {
            to = device.PushToken,
            title = "⚔️ Match disponible",
            body = "Tu próximo enfrentamiento ya comenzó. Entra a BracketSmasher para verlo.",
            sound = "default",           // 👈 OBLIGATORIO para emitir sonido/alerta
            priority = "high",          // 👈 Prioridad alta
            channelId = "default"       // 👈 Canal asignado en React Native
        };


        var json =
            JsonSerializer.Serialize(payload);


        var response =
            await _http.PostAsync(
                "https://exp.host/--/api/v2/push/send",
                new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json"),
                cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
        _logger.LogInformation("Respuesta de Expo: {Response}", responseBody);

        if (!response.IsSuccessStatusCode)
        {
            var error =
                await response.Content.ReadAsStringAsync(
                    cancellationToken);

            _logger.LogError(
                "Error enviando push: {Error}",
                error);

            return;
        }


        _logger.LogInformation(
            "Push enviada a Player {Player}",
            device.PlayerId);
    }
}