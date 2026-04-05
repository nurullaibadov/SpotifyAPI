using SpotifyApi.Domain.Common;
namespace SpotifyApi.Domain.Entities;
public class Artist : BaseEntity {
    public string Name { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsVerified { get; set; } = false;
    public long FollowerCount { get; set; } = 0;
    public Guid UserId { get; set; }
    public virtual User User { get; set; } = null!;
    public virtual ICollection<Album> Albums { get; set; } = new List<Album>();
    public virtual ICollection<Song> Songs { get; set; } = new List<Song>();
}
