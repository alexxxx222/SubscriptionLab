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

    [Fact]
    public void Subscription_ShouldExtend_WhenRenewed()
    {
        var startDate = DateTime.Now.AddDays(-20);

        var subscription = new UserSubscription(
            PlanType.Basic,
            startDate
        );

        subscription.Renew();

        Assert.True(subscription.IsActive());
    }

    [Fact]
    public void Subscription_ShouldChangePlan()
    {
        var subscription = new UserSubscription(
            PlanType.Basic,
            DateTime.Now
        );

        subscription.ChangePlan(PlanType.Premium);

        Assert.Equal(PlanType.Premium, subscription.Plan);
    }
}
