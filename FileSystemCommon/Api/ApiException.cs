using System;
using System.Net;

namespace FileSystemCommon.Api
{
    /// <summary>Fehlerhafte HTTP-Antwort (oder unerwartetes Antwortformat) des Servers.</summary>
    public class ApiException : Exception
    {
        public HttpStatusCode StatusCode { get; }

        /// <summary>Antworttext des Servers, falls lesbar (kann null sein).</summary>
        public string ResponseBody { get; }

        public ApiException(HttpStatusCode statusCode, string message, string responseBody = null,
            Exception innerException = null)
            : base(message, innerException)
        {
            StatusCode = statusCode;
            ResponseBody = responseBody;
        }
    }
}