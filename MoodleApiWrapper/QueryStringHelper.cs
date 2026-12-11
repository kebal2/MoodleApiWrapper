using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;

namespace MoodleApiWrapper;

/// <summary>
/// Replaces System.Web.HttpUtility.ParseQueryString / HttpValueCollection.ToString()
/// with framework types while keeping the NameValueCollection mutation style used by callers.
/// </summary>
public static class QueryStringHelper
{
    public static NameValueCollection ParseQuery(string? query)
    {
        var result = new NameValueCollection();
        if (string.IsNullOrEmpty(query))
            return result;

        foreach (var pair in query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var kv = pair.Split('=', 2);
            var key = Uri.UnescapeDataString(kv[0]);
            var value = kv.Length > 1 ? Uri.UnescapeDataString(kv[1].Replace('+', ' ')) : string.Empty;
            result[key] = value;
        }

        return result;
    }

    public static string ToQueryString(NameValueCollection query)
    {
        return string.Join("&", query.AllKeys.SelectMany(key =>
            query.GetValues(key)!.Select(value => $"{Uri.EscapeDataString(key!)}={Uri.EscapeDataString(value)}")));
    }
}
