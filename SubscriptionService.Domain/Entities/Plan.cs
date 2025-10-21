namespace SubscriptionService.Domain.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public virtual List<Subscription> Subscriptions { get; set; } = [];

        public Plan(string name, decimal price, int durationDays) : base()
        {
            {
                Name = name;
                Price = price;
                DurationDays = durationDays;
            }

        }
    }
}
