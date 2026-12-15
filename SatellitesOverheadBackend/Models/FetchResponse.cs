using System.Net;

namespace SatellitesOverheadBackend.Models;

record FetchResponse
{
    public required string Content;
    public required bool IsSuccessful;
    public HttpRequestException Exception;
}