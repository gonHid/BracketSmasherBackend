using BracketSmasherBackend.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace BracketSmasherBackend.Services;

public class StartGgWatcher
{
    private readonly ILogger<StartGgWatcher> _logger;
    private readonly IConfiguration _configuration;
    private readonly HttpClient _http;


    public StartGgWatcher(
        ILogger<StartGgWatcher> logger,
        IConfiguration configuration,
        HttpClient http)
    {
        _logger = logger;
        _configuration = configuration;
        _http = http;
    }


    public async Task<string?> CheckDeviceAsync(
        Device device,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Revisando Player {Player}",
            device.PlayerId);


        var setId =
            await GetActiveSetAsync(
                device.PlayerId,
                cancellationToken);


        if (setId == null)
            return null;


        if (device.LastNotifiedSetId == setId)
        {
            _logger.LogInformation(
                "Set {SetId} ya notificado para Player {Player}",
                setId,
                device.PlayerId);

            return null;
        }


        return setId;
    }


    private async Task<string?> GetActiveSetAsync(
        long playerId,
        CancellationToken cancellationToken)
    {
        const string query =
        """
        query PlayerSets($id: ID!) {

          player(id:$id) {

            sets(
              page:1
              perPage:5
              filters:{
                state:[2]
              }
            ){

              nodes{

                id
                state

              }

            }

          }

        }
        """;


        var request = new
        {
            query,
            variables = new
            {
                id = playerId
            }
        };


        var json =
            JsonSerializer.Serialize(request);


        using var message =
            new HttpRequestMessage(
                HttpMethod.Post,
                "https://api.start.gg/gql/alpha");


        message.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                _configuration["StartGg:Token"]);


        message.Content =
            new StringContent(
                json,
                Encoding.UTF8,
                "application/json");


        var response =
            await _http.SendAsync(
                message,
                cancellationToken);


        response.EnsureSuccessStatusCode();


        var content =
            await response.Content.ReadAsStringAsync(
                cancellationToken);


        using var document =
            JsonDocument.Parse(content);


        var nodes =
            document.RootElement
                .GetProperty("data")
                .GetProperty("player")
                .GetProperty("sets")
                .GetProperty("nodes");


        foreach (var set in nodes.EnumerateArray())
        {
            var state =
                set.GetProperty("state")
                    .GetInt32();


            if (state == 2)
            {
                var idProperty = set.GetProperty("id");
                return idProperty.ValueKind == JsonValueKind.Number
                    ? idProperty.GetInt64().ToString()
                    : idProperty.GetString();
            }
        }


        return null;
    }
}