namespace SatellitesOverheadBackend.Repositories;

internal static class SatelliteDataLogger
{
    public static async Task<string> ReadFromFileAsync(string filename)
    {
        string result;
        using var streamReader = new StreamReader(filename);
        result = await streamReader.ReadToEndAsync();
        return result;
    }

    public static async Task WriteToFileAsync(string filename, string contents)
    {
        using var streamWriter = new StreamWriter(filename);
        await streamWriter.WriteAsync(contents);
    }
}