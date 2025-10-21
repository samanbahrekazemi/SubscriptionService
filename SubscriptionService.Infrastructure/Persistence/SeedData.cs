using SubscriptionService.Domain.Entities;

namespace SubscriptionService.Infrastructure.Persistence
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext context)
        {
            if (!context.Users.Any())
            {
                var users = new List<User>
                {
                    new User("Saman"),
                    new User("Ayda"),
                    new User("Ali"),
                    new User("Layla"),
                    new User("Ashkan"),
                    new User("Habib"),
                    new User("Lida"),
                    new User("Iman"),
                    new User("Masih"),
                    new User("Mehdi"),
                    new User("Hojjat"),
                };
                context.Users.AddRange(users);
                context.SaveChanges();
            }

            if (!context.Plans.Any())
            {
                var plans = new List<Plan>
                {
                    new Plan("Basic", 10, 30),
                    new Plan("Standard", 20, 30),
                    new Plan("Premium", 50, 30)
                };
                context.Plans.AddRange(plans);
                context.SaveChanges();
            }

            if (!context.Subscriptions.Any())
            {
                var saman = context.Users.First(u => u.Name == "Saman");
                var ayda = context.Users.First(u => u.Name == "Ayda");

                var basicPlan = context.Plans.First(p => p.Name == "Basic");
                var premiumPlan = context.Plans.First(p => p.Name == "Premium");

                var samanSubscription = new Subscription(
                    saman.Id,
                    basicPlan.Id,
                    DateTime.UtcNow,
                    DateTime.UtcNow.AddDays(basicPlan.DurationDays)
                );

                var aydaSubscription = new Subscription(
                  ayda.Id,
                  premiumPlan.Id,
                  DateTime.UtcNow,
                  DateTime.UtcNow.AddDays(premiumPlan.DurationDays)
              );

                context.Subscriptions.Add(samanSubscription);
                context.Subscriptions.Add(aydaSubscription);
                context.SaveChanges();
            }
        }
    }
}
