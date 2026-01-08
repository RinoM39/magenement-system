using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace magenement_system
{
    internal class Product
    {
        // المعرف الفريد للمنتج
        public int ProductID { get; set; }

        public string ProductName { get; set; }

        // الكمية المتوفرة في المستودع
        public int Quantity { get; set; }

        // سعر الشراء (التكلفة على المستودع)
        public decimal PurchasePrice { get; set; }

        // سعر البيع للزبون
        public decimal SalesPrice { get; set; }

        // الربح في القطعة الواحدة (خاصية محسوبة)
        public decimal UnitProfit => SalesPrice - PurchasePrice;

        // الربط مع التصنيف (المفتاح الأجنبي)
        public int CategoryID { get; set; }

        // خاصية للملاحة (للوصول لبيانات التصنيف بسهولة من داخل المنتج)
        public virtual Category Category { get; set; }
    }
}
