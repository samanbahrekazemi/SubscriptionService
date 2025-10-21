namespace SubscriptionService.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Name { get; set; } = default!; 
        public string? Email { get; set; } = default!; 
        public string? Phone { get; set; } = default!; 
        public virtual List<Subscription> Subscriptions { get; set; } = [];

        public User(string name) : base()
        {
            Name = name;
        }

    }
}
