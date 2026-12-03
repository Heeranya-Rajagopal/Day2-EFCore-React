namespace StudentApp.Api.Data;

/// <summary>
/// Thrown by the repositories when SQL Server reports an error (SqlException).
/// Wrapping it keeps controllers independent of ADO.NET types and makes them easy to unit test.
/// </summary>
public class DataAccessException : Exception
{
    public DataAccessException(string message, Exception? inner = null) : base(message, inner) { }
}
