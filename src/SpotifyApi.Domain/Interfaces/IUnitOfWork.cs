using SpotifyApi.Domain.Entities;
namespace SpotifyApi.Domain.Interfaces;
public interface IUnitOfWork : IDisposable {
    IGenericRepository<User> Users { get; }
    IGenericRepository<Artist> Artists { get; }
    IGenericRepository<Album> Albums { get; }
    IGenericRepository<Song> Songs { get; }
    IGenericRepository<Playlist> Playlists { get; }
    IGenericRepository<PlaylistSong> PlaylistSongs { get; }
    IGenericRepository<FavoriteSong> FavoriteSongs { get; }
    IGenericRepository<Subscription> Subscriptions { get; }
    IGenericRepository<UserSubscription> UserSubscriptions { get; }
    Task<int> SaveChangesAsync();
}
