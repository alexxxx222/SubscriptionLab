namespace Subscription;

public enum PlanType
{
    Basic,
    Premium
}

public class UserSubscription
{
    private readonly PlanType _plan;
    private DateTime _endDate;

    public UserSubscription(PlanType plan, DateTime startDate)
    {
        _plan = plan;

        int durationDays = plan == PlanType.Basic ? 30 : 90;
        _endDate = startDate.AddDays(durationDays);
    }

    public bool IsActive()
    {
        return DateTime.Now <= _endDate;
    }

    public void Renew()
    {
        int durationDays = _plan == PlanType.Basic ? 30 : 90;
        _endDate = _endDate.AddDays(durationDays);
    }
}

