using Microsoft.AspNetCore.Mvc;
namespace sample_dotnet_api.Controllers;

[ApiController]
[Route("[controller]")]
public class TestingControllers : ControllerBase 
{
    private static readonly List<string> TestResults = new List<string>() {
        "Stephen Curry", "Lebron James", "Luka Doncic", "Kyrie Irving", "SGA"
    };

    [HttpGet]
    public ActionResult<string> RetrieveARandomPlayer() {
        var index = Random.Shared.Next(TestResults.Count);
        var player = TestResults[index];
        return Ok(player);
    } 

}