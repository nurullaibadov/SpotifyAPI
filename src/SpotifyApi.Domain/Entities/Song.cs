using SpotifyApi.Domain.Common;
using SpotifyApi.Domain.Enums;
namespace SpotifyApi.Domain.Entities;
public class Song : BaseEntity {
    public string Title { get; set; } = string.Empty;
    public TimeSpan Duration { get; set; }
    public string FileUrl { get; set; } = string.Empty;
    public string? CoverUrl { get; set; }
    public long PlayCount { get; set; } = 0;
    public SongStatus Status { get; set; } = SongStatus.Draft;
    public Guid ArtistId { get; set; }
    public virtual Artist Artist { get; set; } = null!;
    public Guid? AlbumId { get; set; }
    public virtual Album? Album { get; set; }
    public virtual ICollection<PlaylistSong> PlaylistSongs { get; set; } = new List<PlaylistSong>();
    public virtual ICollection<FavoriteSong> FavoriteSongs { get; set; } = new List<FavoriteSong>();
}
