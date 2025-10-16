using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{
    public class CustomerSelection
    {
        public int Id { get; set; }
        public string StylePreferance { get; set; }
        public string SizePreferance { get; set; }
        public string ColorPreferance { get; set; }
        public string Occasion { get; set; }

        public int CustomerId { get; set; }
        [ForeignKey(nameof(CustomerId))]
        public Customer Customer { get; set; }
    }
}
