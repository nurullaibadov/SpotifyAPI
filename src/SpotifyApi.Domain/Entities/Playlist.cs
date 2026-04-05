using SpotifyApi.Domain.Common;
namespace SpotifyApi.Domain.Entities;
public class Playlist : BaseEntity {
    public string Name { get; set; } = string.Empty;
    public bool IsPublic { get; set; } = false;
    public Guid UserId { get; set; }
    public virtual User User { get; set; } = null!;
    public virtual ICollection<PlaylistSong> PlaylistSongs { get; set; } = new List<PlaylistSong>();
}
