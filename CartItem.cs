using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace magenement_system
{
    internal class CartItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        // خاصية محسوبة: إجمالي السعر لهذا الصنف (الكمية × سعر الوحدة)
        public decimal SubTotal => Quantity * UnitPrice;
    }
}
