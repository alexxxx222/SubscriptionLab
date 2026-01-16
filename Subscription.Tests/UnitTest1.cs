using Subscription;
using Xunit;

public class SubscriptionTests
{
    [Fact]
    public void NewSubscription_ShouldBeActive()
    {
        var subscription = new UserSubscription(
            PlanType.Basic,
            DateTime.Now
        );

        Assert.True(subscription.IsActive());
    }

    [Fact]
    public void Subscription_ShouldExpire_AfterDuration()
    {
        var startDate = DateTime.Now.AddDays(-40);

        var subscription = new UserSubscription(
            PlanType.Basic,
            startDate
        );

        Assert.False(subscription.IsActive());
    }
}
