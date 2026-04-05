using SpotifyApi.Domain.Common;
namespace SpotifyApi.Domain.Entities;
public class PlaylistSong : BaseEntity {
    public Guid PlaylistId { get; set; }
    public virtual Playlist Playlist { get; set; } = null!;
    public Guid SongId { get; set; }
    public virtual Song Song { get; set; } = null!;
    public int Order { get; set; }
}
