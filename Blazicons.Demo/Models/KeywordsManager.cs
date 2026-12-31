using Newtonsoft.Json;

namespace Blazicons.Demo.Models;

public class KeywordsManager
{
    private Dictionary<string, string>? keywords;

    public IDictionary<string, string> Keywords
    {
        get
        {
            if (keywords is null)
            {
                Reload();
            }

            return keywords!;
        }
    }

    public void AddKeyword(string key, string value)
    {
        var currentValue = string.Empty;
        if (Keywords.TryGetValue(key, out var storedValue))
        {
            currentValue = storedValue;
        }

        var words = currentValue.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
        if (words.Exists(x => x.Equals(value, StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }

        words.Add(value);
        Keywords[key] = string.Join(' ', words);
    }

    public void Reload()
    {
        keywords = JsonConvert.DeserializeObject<Dictionary<string, string>>(Properties.Resources.SearchMeta) ?? [];
    }
}