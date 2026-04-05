using Microsoft.EntityFrameworkCore;
using SpotifyApi.Domain.Entities;
namespace SpotifyApi.Infrastructure.Data;
public class AppDbContext : DbContext {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
    public DbSet<User> Users => Set<User>();
    public DbSet<Artist> Artists => Set<Artist>();
    public DbSet<Album> Albums => Set<Album>();
    public DbSet<Song> Songs => Set<Song>();
    public DbSet<Playlist> Playlists => Set<Playlist>();
    public DbSet<PlaylistSong> PlaylistSongs => Set<PlaylistSong>();
    public DbSet<FavoriteSong> FavoriteSongs => Set<FavoriteSong>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<UserSubscription> UserSubscriptions => Set<UserSubscription>();
    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>(e => { e.HasIndex(u => u.Email).IsUnique(); e.HasIndex(u => u.UserName).IsUnique(); });
        modelBuilder.Entity<PlaylistSong>(e => { e.HasIndex(p => new { p.PlaylistId, p.SongId }).IsUnique(); });
        modelBuilder.Entity<FavoriteSong>(e => { e.HasIndex(f => new { f.UserId, f.SongId }).IsUnique(); });
    }
}
