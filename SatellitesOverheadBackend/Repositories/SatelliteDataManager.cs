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
        string textData;

        if (!File.Exists(storageFilePath) || DateTime.Now - datetimeOfLastWriting > _refreshTime)
        {
           fetchResponse = await satelliteDataFetcher.FetchAsync();
        }
        if (File.Exists(storageFilePath) && (DateTime.Now - datetimeOfLastWriting <= _refreshTime || !fetchResponse.IsSuccessful))
        {
            var readResponse = await satelliteDataLogger.ReadFromFileAsync(storageFilePath);
    
            if (!readResponse.IsSuccessful)
            {
                outputResponse.IsSuccessful = false;
                outputResponse.Exception = readResponse.Exception;
                return outputResponse;
            }

            textData = readResponse.Content;
        }
        else
        {
            if (fetchResponse.IsSuccessful)
            {
                textData = fetchResponse.Content;
                // for now ignore the error of the write function as it will not break the application if the file fails to write
                await satelliteDataLogger.WriteToFileAsync(storageFilePath, fetchResponse.Content);
            }
            else
            {
                outputResponse.IsSuccessful = false;
                outputResponse.Exception = fetchResponse.Exception;
                return outputResponse;
            }
        }

        outputResponse.Content = ParseTextData(textData);
        return outputResponse;
    }

    private static List<SatelliteData> ParseTextData(string textData)
    {
        var satelliteData = new List<SatelliteData>();
        var textDataLines = textData.Split("\n");

        int i = 0;
        while(i < textDataLines.Length)
        {
            if (textDataLines[i].Length > 0 && Char.IsAsciiLetter(textDataLines[i][0]))
            {
                string name = textDataLines[i].TrimEnd('\r', '\n', ' ');
                double meanMotion = double.Parse(textDataLines[i + 2].Substring(52, 11));
                bool isStarlink = name.Contains("STARLINK");

                int launchDigits = int.Parse(textDataLines[i + 1].Substring(9, 2));

                var designator = new InternationalDesignator
                {

                    LaunchYear = (launchDigits < 50) ? 2000 + launchDigits : 1900 + launchDigits,
                    LaunchNumber = int.Parse(textDataLines[i + 1].Substring(11, 3)),
                    PiceOfLaunch = textDataLines[i + 1].Substring(14, 3).TrimEnd()
                };

                satelliteData.Add(new SatelliteData{
                    Name = name,
                    MeanMotion = meanMotion,
                    IsStarlink = isStarlink,
                    Designator = designator
                });
                i += 3;
            }
            else i++;
        }

        return satelliteData;
    }
}