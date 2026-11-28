namespace ProjectBuilder.Web;

/// <summary>
/// Marker type for the UI strings. Inject <c>IStringLocalizer&lt;SharedResource&gt;</c> and write the
/// English text as the key: <c>L["Templates"]</c>. Translations: Resources/SharedResource.&lt;culture&gt;.resx.
/// A missing translation shows the English key, so the page never breaks.
/// </summary>
public sealed class SharedResource;
