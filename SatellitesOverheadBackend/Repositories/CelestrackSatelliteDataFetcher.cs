using SatellitesOverheadBackend.Models;

namespace SatellitesOverheadBackend.Repositories;

public class CelestrackSatelliteDataFetcher : ISatelliteDataFetcher
{
    private readonly string _url = "https://celestrak.org/";
    private readonly string _uri = "NORAD/elements/gp.php?GROUP=active&FORMAT=TLE";

    public async Task<ExceptionResponse<string>> FetchAsync()
    {
        var outputResponse = new ExceptionResponse<string> 
        {
            Content = "",
            IsSuccessful = true,
        };

        try
        {
            var client = new HttpClient();
            using HttpResponseMessage response = await client.GetAsync(_url + _uri);

            response.EnsureSuccessStatusCode();

            outputResponse.Content = await response.Content.ReadAsStringAsync();
            return outputResponse;
        }
        catch (Exception exception)
        {
            outputResponse.IsSuccessful = false;
            outputResponse.Exception = exception;
            return outputResponse;
        }
    } 
}