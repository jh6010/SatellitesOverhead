using SatellitesOverheadBackend.Models;

namespace SatellitesOverheadBackend.Repositories;

internal static class SatelliteDataLogger
{
    public static async IAsyncEnumerable<SatelliteData> ReadFromFileAsync(string filename)
    {
        StreamReader reader = new StreamReader(filename);

        while(!reader.EndOfStream)
        {
            SatelliteData satelliteData = await neco.ReadSatDataAsync(reader);
            yield return satelliteData;
        }
    }
}