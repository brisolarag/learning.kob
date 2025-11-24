using sample_dotnet_api.Models;
using RestSharp;
using System.Text.Json;
using Microsoft.Extensions.Options;


namespace sample_dotnet_api.Repository;
public class NbaPlayerRepository : INbaPlayerRepository
{
    private readonly NbaRapidApiConfig _config;
    public NbaPlayerRepository(IOptions<NbaRapidApiConfig> config) {
        this._config = config.Value;
    }

    public async Task<NbaPlayerResponse?> GetAllPlayers(int? id, string? name, int? team, int? season, string? country, string? search)
    {
        var request = CreatePlayerRequest(id, name, team, season, country, search);
        return await ExecuteRequest(request);
    }

    private async Task<NbaPlayerResponse?> ExecuteRequest(RestRequest request)
    {
        var client = new RestClient();
        RestResponse response = await client.ExecuteAsync(request);
        if (response.IsSuccessful && !string.IsNullOrEmpty(response.Content))
        {
            return JsonSerializer.Deserialize<NbaPlayerResponse>(response.Content);
        }

        return null;
    }

    private RestRequest CreatePlayerRequest(int? id, string? name, int? team, int? season, string? country, string? search)
    {
        var request = new RestRequest($"{this._config.BaseUrl}/players");

        if (id.HasValue)
            request.AddQueryParameter("id", id.ToString());
        if (!string.IsNullOrEmpty(name))
            request.AddQueryParameter("name", name);
        if (team.HasValue)
            request.AddQueryParameter("team", team.ToString());
        if (season.HasValue)
            request.AddQueryParameter("season", season.ToString());
        if (!string.IsNullOrEmpty(country))
            request.AddQueryParameter("country", country);
        if (!string.IsNullOrEmpty(search))
            request.AddQueryParameter("search", search);

        request.AddHeader("x-rapidapi-key", _config.ApiKey);
        request.AddHeader("x-rapidapi-host", "api-nba-v1.p.rapidapi.com");

        return request;
    }
}