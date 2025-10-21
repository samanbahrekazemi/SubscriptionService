namespace SubscriptionService.Domain.Entities
{
    public class Subscription : BaseEntity
    {
        public Guid UserId { get; set; }
        public virtual User? User { get; set; }     
        public Guid PlanId { get; set; }
        public virtual Plan? Plan { get; set; }     
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public bool IsActive => DateTime.UtcNow <= EndDate;

        public Subscription(Guid userId, Guid planId, DateTime startDate, DateTime endDate) : base()
        {
            {
                UserId = userId;
                PlanId = planId;
                StartDate = startDate;
                EndDate = endDate;
            }
        }


    }
}
