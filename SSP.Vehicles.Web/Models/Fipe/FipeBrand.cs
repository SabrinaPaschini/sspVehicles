using System.Text.Json.Serialization;
namespace SSP.Vehicles.Web.Models;

public class FipeBrand
{
    [JsonPropertyName("code")]
    public string?  FipeBrandCode { get; set; }
    [JsonPropertyName("name")]
    public string? FipeBrandName  { get; set; }
}