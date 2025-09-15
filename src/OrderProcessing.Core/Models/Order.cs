using System;
using System.ComponentModel.DataAnnotations;

namespace OrderProcessing.Core.Models
{
    public enum OrderStatus
    {
        Pending = 0,
        Validating = 1,
        Processed = 2,
        Failed = 3
    }

    public class Order
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string CustomerName { get; set; } = string.Empty;
        public string Item { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? FailureReason { get; set; }
    }
}
