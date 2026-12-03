using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SpotifyAPI.Web;

namespace LyricsDownloaderGUI
{
    public class SpotifyTrackResult
    {
        public string TrackName { get; set; } = "";
        public string ArtistName { get; set; } = "";
        public string SpotifyUrl { get; set; } = "";
        public string TrackId { get; set; } = "";
        public string AlbumArtUrl { get; set; } = "";
        public int DurationMs { get; set; } = 0;

        public string DurationFormatted
        {
            get
            {
                var span = TimeSpan.FromMilliseconds(DurationMs);
                return $"{(int)span.TotalMinutes}:{span.Seconds:D2}";
            }
        }

        public override string ToString() => $"{TrackName} - {ArtistName}";
    }

    public class SpotifySearcher
    {
        private SpotifyClient? _spotifyClient;
        private readonly string _clientId;
        private readonly string _clientSecret;

        public SpotifySearcher(string clientId, string clientSecret)
        {
            _clientId = clientId;
            _clientSecret = clientSecret;
        }

        public async Task<bool> AuthenticateAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_clientId) || string.IsNullOrWhiteSpace(_clientSecret))
                {
                    throw new InvalidOperationException("Spotify Client ID and Secret must be provided.");
                }

                var request = new ClientCredentialsRequest(_clientId, _clientSecret);
                var response = await new OAuthClient().RequestToken(request);
                _spotifyClient = new SpotifyClient(response.AccessToken);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to authenticate with Spotify: {ex.Message}", ex);
            }
        }

        public async Task<List<SpotifyTrackResult>> SearchTracksAsync(string query)
        {
            if (_spotifyClient == null)
            {
                throw new InvalidOperationException("Not authenticated. Call AuthenticateAsync first.");
            }

            try
            {
                var searchRequest = new SearchRequest(SearchRequest.Types.Track, query);
                var searchResponse = await _spotifyClient.Search.Item(searchRequest);

                var results = searchResponse.Tracks.Items
                    ?.Where(t => t != null)
                    .Select(track => new SpotifyTrackResult
                    {
                        TrackName = track.Name,
                        ArtistName = string.Join(", ", track.Artists.Select(a => a.Name)),
                        SpotifyUrl = track.ExternalUrls?.FirstOrDefault().Value ?? "",
                        TrackId = track.Id,
                        // Images are ordered largest-first; take the first one for best quality.
                        AlbumArtUrl = track.Album?.Images?.FirstOrDefault()?.Url ?? "",
                        DurationMs = track.DurationMs
                    })
                    .ToList() ?? new List<SpotifyTrackResult>();

                return results;
            }
            catch (Exception ex)
            {
                throw new Exception($"Search failed: {ex.Message}", ex);
            }
        }
    }
}