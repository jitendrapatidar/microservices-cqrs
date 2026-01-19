using ECom.Domain.Entities;

namespace ECom.Domain.Events;

public record OrderCreatedEvent(Order Order);
