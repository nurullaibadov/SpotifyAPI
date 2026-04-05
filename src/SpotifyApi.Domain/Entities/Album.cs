using SpotifyApi.Domain.Common;
namespace SpotifyApi.Domain.Entities;
public class Album : BaseEntity {
    public string Title { get; set; } = string.Empty;
    public string? CoverUrl { get; set; }
    public DateOnly? ReleaseDate { get; set; }
    public Guid ArtistId { get; set; }
    public virtual Artist Artist { get; set; } = null!;
    public virtual ICollection<Song> Songs { get; set; } = new List<Song>();
}
