namespace Aux_Claviers_Citoyens.Api.Controllers.Web;

public static class Images
{
    // Limits stored image links to web URLs before rendering them.
    public static string? WebUrl(string? value)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri))
            return null;
        return uri.Scheme is "http" or "https" ? uri.AbsoluteUri : null;
    }
}
