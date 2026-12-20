namespace SatellitesOverheadBackend.Models;

public record InternationalDesignator
{
    public required int LaunchYear {get; set;}
    public required int LaunchNumber {get; set;}
    public required string PiceOfLaunch {get; set;}
}