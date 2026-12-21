using System.Text;
using SatellitesOverheadBackend.Models;

namespace SatellitesOverheadBackend.Repositories;

abstract public class SatelliteDataFetcher : ISatelliteDataFetcher
{
    protected string _url;
    protected string _uri;

    public async Task<ExceptionResponse<string>> FetchAsync()
    {
        if (string.IsNullOrEmpty(_url) || string.IsNullOrEmpty(_uri))
        {
            throw new InvalidOperationException();
        }

        var outputResponse = new ExceptionResponse<string> 
        {
            IsSuccessful = true,
        };

        try
        {
            using var client = new HttpClient();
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