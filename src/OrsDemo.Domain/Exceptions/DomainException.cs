namespace OrsDemo.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
    public DomainException(string message, Exception inner) : base(message, inner) { }
}

public class InvalidCoordinateException : DomainException
{
    public InvalidCoordinateException(double longitude, double latitude)
        : base($"Invalid coordinate: lon={longitude}, lat={latitude}. Longitude must be in [-180,180] and latitude in [-90,90].") { }
}

public class OrsApiException : DomainException
{
    public int StatusCode { get; }
    public OrsApiException(int statusCode, string message) : base(message) => StatusCode = statusCode;
}
