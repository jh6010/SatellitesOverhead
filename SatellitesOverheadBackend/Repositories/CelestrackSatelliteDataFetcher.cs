using System.Text;
using SatellitesOverheadBackend.Models;

namespace SatellitesOverheadBackend.Repositories;

public class CelestrackSatelliteDataFetcher : SatelliteDataFetcher
{
    public CelestrackSatelliteDataFetcher()
    {
        _url = "https://celestrak.org/";
        _uri = "NORAD/elements/gp.php?GROUP=active&FORMAT=TLE";
    }
}