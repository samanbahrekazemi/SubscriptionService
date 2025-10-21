using System;

namespace SubscriptionService.Domain.Entities
{
    public abstract class BaseEntity
    {
        // Encapsulated Id property
        public Guid Id { get; private set; }

        // Constructor for new entity
        protected BaseEntity()
        {
            Id = Guid.NewGuid();
        }

        // Constructor for existing entity (e.g., modify scenario)
        protected BaseEntity(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Id cannot be empty", nameof(id));

            Id = id;
        }

        // Method to manually set Id if necessary (optional)
        public void SetId(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Id cannot be empty", nameof(id));

            Id = id;
        }
    }
}
