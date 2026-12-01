using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP_02
{
    public partial class Products
    {
        public bool IsBigDiscount => Discount > 15;
        public bool IsOutOfStock => QuantityInStock <= 0;
        public bool HasDiscount => Discount > 0;
        public decimal FinalPrice => Price * (1 - ((decimal)Discount / 100m));
    }
}
