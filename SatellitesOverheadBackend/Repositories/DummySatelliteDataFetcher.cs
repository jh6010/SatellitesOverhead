using System.Text;
using SatellitesOverheadBackend.Models;

namespace SatellitesOverheadBackend.Repositories;

public class DummySatelliteDataFetcher : CelestrackSatelliteDataFetcher 
{
    public DummySatelliteDataFetcher()
    {
        _url = "http://localhost:5196/";
        _uri = "GetActiveSatellitesTleData";
    }
}