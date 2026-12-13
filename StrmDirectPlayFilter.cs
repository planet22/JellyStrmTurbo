using MediaBrowser.Model.Dto;
using MediaBrowser.Model.MediaInfo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Jellyfin.Plugin.StrmTurbo;

/// <summary>
/// Rewrites PlaybackInfo responses so remote HTTP(S) sources (.strm contents) are marked
/// Direct Play, telling the client to open MediaSourceInfo.Path itself.
/// </summary>
public class StrmDirectPlayFilter : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        var cfg = Plugin.Instance?.Configuration;
        if (cfg is { EnableDirectPlay: true }
            && context.Result is ObjectResult { Value: PlaybackInfoResponse info }
            && info.MediaSources is not null)
        {
            foreach (var source in info.MediaSources)
            {
                if (!IsRemoteHttp(source))
                {
                    continue;
                }

                source.SupportsDirectPlay = true;
                source.SupportsDirectStream = cfg.AllowDirectStream;
                if (cfg.DisableTranscoding)
                {
                    source.SupportsTranscoding = false;
                    source.TranscodingUrl = null;
                    source.TranscodingContainer = null;
                }
            }
        }

        await next().ConfigureAwait(false);
    }

    private static bool IsRemoteHttp(MediaSourceInfo s) =>
        s.IsRemote
        && s.Protocol == MediaProtocol.Http
        && s.Path is not null
        && (s.Path.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || s.Path.StartsWith("https://", StringComparison.OrdinalIgnoreCase));
}
