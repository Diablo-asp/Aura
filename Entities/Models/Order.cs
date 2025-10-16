using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
    public enum OrderStats
    {
        pending,
        procession,
        shipped,
        inWay,
        Completed,
        Canceled,
        Refunded
    }
    public enum PaymentMethod
    {
        Visa,
        Cash
    }
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }
        public DateTime OrderDate { get; set; }
        public double TotalPrice { get; set; }
        public OrderStats OrderStats { get; set; }
        public string? Carrier { get; set; }
        public int? CarrierId { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string? PaymentId { get; set; }
        public string? SessionId { get; set; }
        public int AddressId { get; set; }
        [ForeignKey("AddressId")]
        public Address Address { get; set; }
    }
}
