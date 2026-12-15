using SatellitesOverheadBackend.Models;

namespace SatellitesOverheadBackend.Repositories;

internal static class SatelliteDataFetcher
{
    private static readonly string _url = "https://celestrak.org/";
    private static readonly string _uri = "NORAD/elements/gp.php?GROUP=stations&FORMAT=TLE";

    public static async Task<FetchResponse> FetchAsync()
    {
        var fetchResponse = new FetchResponse 
        {
            Content = "",
            IsSuccessful = true,
        };

        try
        {
            var client = new HttpClient();
            using HttpResponseMessage response = await client.GetAsync(_url + _uri);

            response.EnsureSuccessStatusCode();

            fetchResponse.Content = await response.Content.ReadAsStringAsync();
            return fetchResponse;
        }
        catch (HttpRequestException exception)
        {
            fetchResponse.IsSuccessful = false;
            fetchResponse.Exception = exception;
            return fetchResponse;
        }
    } 
}