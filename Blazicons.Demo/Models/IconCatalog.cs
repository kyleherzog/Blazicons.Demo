using System.Reflection;

namespace Blazicons.Demo.Models;

/// <summary>
/// Builds the list of all available icons once, so that it can be reused each time the icon browser is opened.
/// </summary>
public class IconCatalog
{
    private static readonly Type[] libraries =
    [
        typeof(BootstrapIcon),
        typeof(DeviconLine),
        typeof(DeviconOriginal),
        typeof(DeviconPlain),
        typeof(FlagIcon4x3),
        typeof(FlagIcon1x1),
        typeof(FluentUiIcon),
        typeof(FluentUiFilledIcon),
        typeof(FontAwesomeRegularIcon),
        typeof(FontAwesomeSolidIcon),
        typeof(GoogleMaterialFilledIcon),
        typeof(GoogleMaterialOutlinedIcon),
        typeof(GoogleMaterialRoundIcon),
        typeof(GoogleMaterialSharpIcon),
        typeof(GoogleMaterialTwoToneIcon),
        typeof(Ionicon),
        typeof(Lucide),
        typeof(MdiIcon),
    ];

    private readonly KeywordsManager keywordsManager;

    private List<IconEntry>? icons;

    public IconCatalog(KeywordsManager keywordsManager)
    {
        this.keywordsManager = keywordsManager;
    }

    public IList<IconEntry> Icons => icons ??= LoadIcons();

    /// <summary>
    /// Clears any selections and unsaved edits left over from a previous visit to the icon browser.
    /// </summary>
    public void ResetState()
    {
        foreach (var icon in Icons)
        {
            icon.IsSelected = false;
            icon.KeywordsPending = null;
        }
    }

    private void AddLibraryIcons(List<IconEntry> target, Type library)
    {
        // Assembly.GetName() is expensive, so only call it once per library.
        var assemblyName = library.Assembly.GetName().Name ?? string.Empty;
        var keywords = keywordsManager.Keywords;

        var properties = library.GetProperties(BindingFlags.Public | BindingFlags.Static)
            .Where(x => x.PropertyType == typeof(SvgIcon))
            .OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase);

        foreach (var property in properties)
        {
            var entry = new IconEntry(property)
            {
                Name = property.Name,
                Library = library.Name,
                Assembly = assemblyName,
            };

            if (keywords.TryGetValue(entry.Code, out var value))
            {
                entry.Keywords = value;
            }

            target.Add(entry);
        }
    }

    private List<IconEntry> LoadIcons()
    {
        var result = new List<IconEntry>();
        foreach (var library in libraries)
        {
            AddLibraryIcons(result, library);
        }

        return result;
    }
}