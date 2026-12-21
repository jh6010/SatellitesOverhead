# SatellitesOverhead backend

### Overview

This is the api of the project. This part of the project fetches, handles and parses the data from the celestrack api.

### Setup

The only requirement is that you have .NET installed, idealy the latests version but i have not checked with which version this project works with. No setup is required. You can clone the parent repository  repository, go inside the folder and run ```dotnet run```.

### Endpoints
There are three GET endpoints.
- **SatellitesOverhead/CountSatellitesInEachOrbitType**

  This endpoint returns the amounts of satellites in low Earth orbit, medium Earth orbit and geostationary Earth orbit. It returns the JSON file below.
  ```
  {
    "inLowEarthOrbit":14754,
    "inMediumEarthOrbit":220,
    "inGeostationaryEarthOrbit":557
  }
  ```

- **SatellitesOverhead/CalculateFractionOfStarlinkSatellites**

  This endpoint reAturns the fraction of all satellites tracked by celestrack which are part of the Starlink constellation of LEO satellites. It returns a single floating point number between 0 and 1.

- **SatellitesOverhead/GetNMostRecentlyLaunchedSatellites**

  This endpoint returns all the data used by the api of N most recently launched satellites. A request to this endpoint looks like this:
  ```
  SatellitesOverhead/GetNMostRecentlyLaunchedSatellites?n=1
  ```
  where n is the number of satellites returned. 
  
  This endpoint returns the data in the from of the JSON file below.
  ```
  [
    {
      "name":"STARLINK-38086",
      "meanMotion":15.33438762,
      "isStarlink":true,
      "designator":
      {
        "launchYear":2026,
        "launchNumber":159,
        "piceOfLaunch":"Z"
      }
    }

    ...
  ]
  ```

### Design

![UML diagram](UML_diagram.png)

The SatelliteDataManager class is the interface by wich the SatelliteDataServices class gets data using the GetSatellitesAsync function. It is responsible for parsing the data into a
list of SatelliteData models and also the logic of wheter it should fetch new data or read already fethed data from a storage file. It is instantiated as a Singleton using the builder
and uses two other Singletons which must implement ISatelliteDataFetcher and ISatelliteDataLogger. For now only SatelliteDataFetcher and SatelliteDataLogger are the only
classes which implement each respectivly. SatelliteDataFetcher is marked abstract and two classes inherit it, CelestrackSatelliteDataFetcher DummySatelliteDataFetcher and only change the
url from wich to fetch from. This DI ensures that if there were a need to make a new Fetcher class no part of the SatelliteDataManager would need to change.
SatelliteDataServices uses SatelliteDataManager and is also instantiated as a Singleton using the builder. Its responsibility is quering the data and making conclusions.
The SatellitesOverheadController uses SatelliteDataServices and exposes the services to the web app api. The ExceptionResponse class is used to propagate errors and is used to ensure
the api will not crash despite a unexpected error.

The SatelliteDataManager class logic regarding wheter to fetch or read from file is simplified because this way it is easier to manage the lifetimes of the StreamReader objects.
It first checks wheter the storage file doesnt exists or the time since last writing is logner than 12 hours and if so it attempts to fetch. If succesful it writes the result into a file
not using StreamReader. Then regardless of what happened prior it tries to open the written to file using StreamReader and then parse the data.
