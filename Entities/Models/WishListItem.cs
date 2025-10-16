using Microsoft.EntityFrameworkCore;
using Stripe.Climate;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{
    [PrimaryKey(nameof(WishListId), nameof(ProductId))]
    public class WishListItem
    {
        public int Id { get; set; }
        public DateTime AddedAt { get; set; }

        public int WishListId { get; set; }
        [ForeignKey(nameof(WishListId))]
        public WishList WishList { get; set; }
        public int ProductId { get; set; }
        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }
    }
}
