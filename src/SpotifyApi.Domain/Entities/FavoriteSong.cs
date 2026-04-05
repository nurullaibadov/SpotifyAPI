using SpotifyApi.Domain.Common;
namespace SpotifyApi.Domain.Entities;
public class FavoriteSong : BaseEntity {
    public Guid UserId { get; set; }
    public virtual User User { get; set; } = null!;
    public Guid SongId { get; set; }
    public virtual Song Song { get; set; } = null!;
}
