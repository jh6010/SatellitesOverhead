using System.IO;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using SatellitesOverheadBackend.Models;

namespace SatellitesOverheadBackend.Repositories;

static class SatelliteDataManager
{
    // timespan in between fetches
    private static readonly TimeSpan _refreshTime = TimeSpan.FromHours(12);
    private static readonly string _storageFilename = "satoverhead.txt";

    public static async Task<List<SatelliteData>> GetSatellitesAsync()
    {
        string storageFilePath = Path.GetTempPath() + _storageFilename;
        DateTime datetimeOfLastWriting = File.GetLastWriteTime(storageFilePath);

        string textData = "";

        if (!File.Exists(storageFilePath) || DateTime.Now - datetimeOfLastWriting > _refreshTime)
        {
           textData = (await SatelliteDataFetcher.FetchAsync()).Content;
           await SatelliteDataLogger.WriteToFileAsync(storageFilePath, textData);
        }
        else
        {
           textData = await SatelliteDataLogger.ReadFromFileAsync(storageFilePath);
        }
        return ParseTextData(textData);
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

                    launchYear = (launchDigits < 50) ? 2000 + launchDigits : 1900 + launchDigits,
                    launchNumber = int.Parse(textDataLines[i + 1].Substring(11, 3)),
                    piceOfLaunch = textDataLines[i + 1].Substring(14, 3).TrimEnd()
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