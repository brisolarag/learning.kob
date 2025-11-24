using sample_dotnet_api.Models;

namespace sample_dotnet_api.Repository;

public interface INbaPlayerRepository
{
    Task<NbaPlayerResponse?> GetAllPlayers(int? id, string? name, int? team, int? season, string? country, string? search);
}
