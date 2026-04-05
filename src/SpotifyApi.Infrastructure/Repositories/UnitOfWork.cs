using SpotifyApi.Domain.Interfaces;
using SpotifyApi.Domain.Entities;
using SpotifyApi.Infrastructure.Data;
namespace SpotifyApi.Infrastructure.Repositories;
public class UnitOfWork : IUnitOfWork {
    private readonly AppDbContext _ctx;
    public IGenericRepository<User> Users { get; }
    public IGenericRepository<Artist> Artists { get; }
    public IGenericRepository<Album> Albums { get; }
    public IGenericRepository<Song> Songs { get; }
    public IGenericRepository<Playlist> Playlists { get; }
    public IGenericRepository<PlaylistSong> PlaylistSongs { get; }
    public IGenericRepository<FavoriteSong> FavoriteSongs { get; }
    public IGenericRepository<Subscription> Subscriptions { get; }
    public IGenericRepository<UserSubscription> UserSubscriptions { get; }
    public UnitOfWork(AppDbContext ctx) {
        _ctx = ctx; Users = new GenericRepository<User>(ctx); Artists = new GenericRepository<Artist>(ctx);
        Albums = new GenericRepository<Album>(ctx); Songs = new GenericRepository<Song>(ctx);
        Playlists = new GenericRepository<Playlist>(ctx); PlaylistSongs = new GenericRepository<PlaylistSong>(ctx);
        FavoriteSongs = new GenericRepository<FavoriteSong>(ctx); Subscriptions = new GenericRepository<Subscription>(ctx);
        UserSubscriptions = new GenericRepository<UserSubscription>(ctx);
    }
    public async Task<int> SaveChangesAsync() => await _ctx.SaveChangesAsync();
    public void Dispose() => _ctx.Dispose();
}
