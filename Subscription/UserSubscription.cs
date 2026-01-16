namespace Subscription;

public enum PlanType
{
    Basic,
    Premium
}

public class UserSubscription
{
    private readonly PlanType _plan;
    private readonly DateTime _startDate;

    public UserSubscription(PlanType plan, DateTime startDate)
    {
        _plan = plan;
        _startDate = startDate;
    }

    public bool IsActive()
    {
        int durationDays = _plan == PlanType.Basic ? 30 : 90;
        return DateTime.Now <= _startDate.AddDays(durationDays);
    }
}
