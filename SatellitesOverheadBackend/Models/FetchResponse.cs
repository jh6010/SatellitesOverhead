using System.Net;

namespace SatellitesOverheadBackend.Models;

public record FetchResponse
{
    public required string Content;
    public required bool IsSuccessful;
    public HttpRequestException Exception;
}