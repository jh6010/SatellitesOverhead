namespace SatellitesOverheadBackend.Models;

public class ExceptionResponse<T>
{
    public T Content;
    public required bool IsSuccessful;
    public Exception Exception;
}