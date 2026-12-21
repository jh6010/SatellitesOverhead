using System.IO;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using SatellitesOverheadBackend.Models;

namespace SatellitesOverheadBackend.Repositories;

public class SatelliteDataManager(ISatelliteDataFetcher satelliteDataFetcher, ISatelliteDataLogger satelliteDataLogger)
{
    // timespan in between fetches
    private static readonly TimeSpan _refreshTime = TimeSpan.FromHours(12);
    private static readonly string _storageFilename = "satoverhead.txt";

    public async Task<ExceptionResponse<List<SatelliteData>>> GetSatellitesAsync()
    {
        string storageFilePath = Path.GetTempPath() + _storageFilename;
        DateTime datetimeOfLastWriting = File.GetLastWriteTime(storageFilePath);

        var outputResponse = new ExceptionResponse<List<SatelliteData>> 
        {
            IsSuccessful = true
        };

        var fetchResponse = new ExceptionResponse<string> 
        {
            IsSuccessful = true
        };

        if (!File.Exists(storageFilePath) || DateTime.Now - datetimeOfLastWriting > _refreshTime)
        {
            fetchResponse = await satelliteDataFetcher.FetchAsync();

            if (fetchResponse.IsSuccessful)
            {
                await satelliteDataLogger.WriteToFileAsync(storageFilePath, fetchResponse.Content);
            }
        }

        {
            var readResponse = await satelliteDataLogger.ReadFromFileAsync(storageFilePath);

            if (!readResponse.IsSuccessful)
            {
                outputResponse.IsSuccessful = false;
                outputResponse.Exception = fetchResponse.IsSuccessful ? readResponse.Exception : fetchResponse.Exception;
                return outputResponse;
            }

            using var streamReader = readResponse.Content; 
            outputResponse.Content = await ParseData(streamReader);
        }

        return outputResponse;
    }

    private static async Task<List<SatelliteData>> ParseData(StreamReader streamReader)
    {
        var satelliteData = new List<SatelliteData>();

        string line;
        while ((line = await streamReader.ReadLineAsync()) != null)
        {
            if (line.Length > 0 && Char.IsAsciiLetter(line[0]))
            {
                var nextLine = await streamReader.ReadLineAsync();
                var nextNextLine = await streamReader.ReadLineAsync();

                string name = line.TrimEnd('\r', '\n', ' ');
                double meanMotion = double.Parse(nextNextLine.Substring(52, 11));
                bool isStarlink = name.Contains("STARLINK");

                int launchDigits = int.Parse(nextLine.Substring(9, 2));

                var designator = new InternationalDesignator
                {

                    LaunchYear = (launchDigits < 50) ? 2000 + launchDigits : 1900 + launchDigits,
                    LaunchNumber = int.Parse(nextLine.Substring(11, 3)),
                    PiceOfLaunch = nextLine.Substring(14, 3).TrimEnd()
                };

                satelliteData.Add(new SatelliteData{
                    Name = name,
                    MeanMotion = meanMotion,
                    IsStarlink = isStarlink,
                    Designator = designator
                });
            }
            else await streamReader.ReadLineAsync();
        }

        return satelliteData;
    }
}