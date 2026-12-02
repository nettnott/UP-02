using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace UP_02
{
    public partial class Products
    {
        /// <summary>
        /// Путь к фото товара. Если фото нет — возвращает заглушку.
        /// </summary>
        public string PhotoPath
        {
            get
            {
                if (string.IsNullOrEmpty(Image) || !File.Exists(Image))
                {
                    return "Resources/picture.png";
                }
                return Image;
            }
        }

        public bool IsBigDiscount => Discount > 15;
        public bool IsOutOfStock => QuantityInStock <= 0;
        public bool HasDiscount => Discount > 0;
        public decimal FinalPrice => Price * (1 - ((decimal)Discount / 100m));
    }
}
