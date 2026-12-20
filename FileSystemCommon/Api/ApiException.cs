using System;
using System.Net;

namespace FileSystemCommon.Api
{
    /// <summary>Fehlerhafte HTTP-Antwort (oder unerwartetes Antwortformat) des Servers.</summary>
    public class ApiException(
        HttpStatusCode statusCode,
        string message,
        string? responseBody = null,
        Exception? innerException = null)
        : Exception(message, innerException)
    {
        public HttpStatusCode StatusCode { get; } = statusCode;

        /// <summary>Antworttext des Servers, falls lesbar (kann null sein).</summary>
        public string? ResponseBody { get; } = responseBody;
    }
}