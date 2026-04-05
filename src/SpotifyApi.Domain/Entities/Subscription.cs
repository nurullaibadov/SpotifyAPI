using SpotifyApi.Domain.Common;
using SpotifyApi.Domain.Enums;
namespace SpotifyApi.Domain.Entities;
public class Subscription : BaseEntity {
    public string Name { get; set; } = string.Empty;
    public SubscriptionType Type { get; set; }
    public decimal Price { get; set; }
    public int MaxPlaylistCount { get; set; }
}
