using Subscription;

Console.WriteLine("=== Subscription Demo (Docker) ===");

var subscription = new UserSubscription(
    PlanType.Basic,
    DateTime.Now.AddDays(-10)
);

Console.WriteLine($"Plan: {subscription.Plan}");
Console.WriteLine($"Active: {subscription.IsActive()}");

Console.WriteLine("Renewing subscription...");
subscription.Renew();

Console.WriteLine($"Active after renew: {subscription.IsActive()}");

Console.WriteLine("Changing plan to Premium...");
subscription.ChangePlan(PlanType.Premium);

Console.WriteLine($"New plan: {subscription.Plan}");
Console.WriteLine($"Active after plan change: {subscription.IsActive()}");

Console.WriteLine("=== Demo finished ===");
