using System.Text.RegularExpressions;

namespace PiTAW.Tests.Integration;

public static class FormExtensions
{
    // Opens the page with the form, takes its token and sends the form like a browser
    public static async Task<HttpResponseMessage> SendFormAsync(this HttpClient client, string url, Dictionary<string, string> fields)
    {
        var html = await client.GetStringAsync(url);
        var token = Regex.Match(html, "name=\"__RequestVerificationToken\".*?value=\"(.+?)\"").Groups[1].Value;

        var allFields = new Dictionary<string, string>(fields) { ["__RequestVerificationToken"] = token };
        return await client.PostAsync(url, new FormUrlEncodedContent(allFields));
    }
}
