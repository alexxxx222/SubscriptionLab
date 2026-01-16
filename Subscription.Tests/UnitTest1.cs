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
}
