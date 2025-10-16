using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string LoyaltyTire { get; set; }
        public int LoyaltyPoint { get; set; }
        public int DefaultAddressId { get; set; }
        [ForeignKey(nameof(DefaultAddressId))]
        public Address Address { get; set; }
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }
    }
}
