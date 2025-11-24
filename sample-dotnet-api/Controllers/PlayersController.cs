using Microsoft.AspNetCore.Mvc;
using sample_dotnet_api.Repository;

namespace sample_dotnet_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlayersController : ControllerBase
{
    private readonly INbaPlayerRepository _playerRepository;

    public PlayersController(INbaPlayerRepository playerRepository)
    {
        _playerRepository = playerRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetPlayers([FromQuery] int? id, [FromQuery] string? name, [FromQuery] int? team, [FromQuery] int? season, [FromQuery] string? country, [FromQuery] string? search)
    {
        var playersResponse = await _playerRepository.GetAllPlayers(id, name, team, season, country, search);
        return playersResponse != null ? Ok(playersResponse) : NotFound();
    }
}