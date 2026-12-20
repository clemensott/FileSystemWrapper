using System;
using System.Text;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using FileSystemCommon.Api.Models.FileSystem;
using FileSystemCommon.Api.Models.Configuration;
using System.Threading.Tasks;

namespace FileSystemCommon
{
    public static class Utils
    {
        public static string ReplaceNonAscii(string text, char replace = '_')
        {
            StringBuilder builder = new StringBuilder(text.Length);
            foreach (char c in text)
            {
                builder.Append(Convert.ToInt32(c) < 128 ? c : replace);
            }

            return builder.ToString();
        }

        public static string FormatSizeSortable(long size)
        {
            return size.ToString().PadLeft(15, '0');
        }
        
        public static Uri GetUri(string resource, IEnumerable<KeyValuePair<string, string>> values = null)
        {
            IEnumerable<string> queryPairs = values?.Select(p => string.Format("{0}={1}", p.Key, WebUtility.UrlEncode(p.Value)));
            string query = string.Join("&", queryPairs ?? Enumerable.Empty<string>());
            string url = string.Format("{0}?{1}", resource, query);

            try
            {
                return new Uri(url, UriKind.Relative);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Returns partial data from front and end of file stream.
        /// </summary>
        /// <param name="stream">File stream</param>
        /// <param name="size">Amount of bytes to take from front and end of file. Max Value is file length. Returned byte is double this size.</param>
        /// <returns></returns>
        public static async Task<byte[]> GetPartialBinary(Stream stream, int size)
        {
            int useSize = (int)Math.Min(size, stream.Length);
            byte[] data = new byte[useSize * 2];

            await stream.ReadAsync(data, 0, useSize);
            stream.Seek(-useSize, SeekOrigin.End);
            await stream.ReadAsync(data, useSize, useSize);

            return data;
        }
    }
}
