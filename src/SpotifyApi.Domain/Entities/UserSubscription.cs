using SpotifyApi.Domain.Common;
namespace SpotifyApi.Domain.Entities;
public class UserSubscription : BaseEntity {
    public Guid UserId { get; set; }
    public virtual User User { get; set; } = null!;
    public Guid SubscriptionId { get; set; }
    public virtual Subscription Subscription { get; set; } = null!;
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; } = true;
}
