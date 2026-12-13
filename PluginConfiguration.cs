using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.StrmTurbo;

public class PluginConfiguration : BasePluginConfiguration
{
    /// <summary>Force remote strm sources to Direct Play (client opens the URL itself).</summary>
    public bool EnableDirectPlay { get; set; } = true;

    /// <summary>Strip transcoding so the server never proxies/transcodes the remote stream.</summary>
    public bool DisableTranscoding { get; set; } = true;

    /// <summary>Also advertise Direct Stream (some clients need it as a fallback). Off = Direct Play only.</summary>
    public bool AllowDirectStream { get; set; } = false;
}
