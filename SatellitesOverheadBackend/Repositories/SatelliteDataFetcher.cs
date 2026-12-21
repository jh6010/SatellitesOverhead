using System.Text;
using SatellitesOverheadBackend.Models;

namespace SatellitesOverheadBackend.Repositories;

abstract public class SatelliteDataFetcher : ISatelliteDataFetcher
{
    protected string _url;
    protected string _uri;

    public async Task<ExceptionResponse<StreamReader>> FetchAsync()
    {
        if (string.IsNullOrEmpty(_url) || string.IsNullOrEmpty(_uri))
        {
            throw new InvalidOperationException();
        }

        var outputResponse = new ExceptionResponse<StreamReader> 
        {
            IsSuccessful = true,
        };

        try
        {
            using var client = new HttpClient();
            using HttpResponseMessage response = await client.GetAsync(_url + _uri);

            response.EnsureSuccessStatusCode();

            var stream = await response.Content.ReadAsStreamAsync();
            outputResponse.Content = new StreamReader(stream, Encoding.UTF8);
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