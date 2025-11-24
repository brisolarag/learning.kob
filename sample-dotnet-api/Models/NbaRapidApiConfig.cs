using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace sample_dotnet_api.Models;
public class NbaRapidApiConfig
{
    public string BaseUrl { get; set; } = null!;
    public string ApiKey { get; set; } = null!;
}