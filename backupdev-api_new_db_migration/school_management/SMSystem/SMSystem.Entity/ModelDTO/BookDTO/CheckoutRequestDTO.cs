using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.BookDTO
{
    public class CheckoutRequestDTO
    {
        public int BookId { get; set; }
        public int TransactionId { get; set; }
        public string BorrowerName { get; set; } = string.Empty;
    }
}
