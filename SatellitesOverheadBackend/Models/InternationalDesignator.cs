namespace SatellitesOverheadBackend.Models;

record InternationalDesignator
{
    public required int launchYear {get; set;}
    public required int launchNumber {get; set;}
    public required string piceOfLaunch {get; set;}
}