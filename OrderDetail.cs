using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace magenement_system
{
    internal class OrderDetail
    {
        // معرف فريد لكل سطر في الفاتورة
        public int DetailID { get; set; }

        // ربط مع الفاتورة الأساسية
        public int OrderID { get; set; }
        public virtual Order Order { get; set; }

        // ربط مع المنتج
        public int ProductID { get; set; }
        public virtual Product Product { get; set; }

        // الكمية المباعة (وقت العملية)
        public int QuantitySold { get; set; }

        // سعر البيع (وقت العملية - لحمايته من تغير الأسعار مستقبلاً)
        public decimal UnitPrice { get; set; }
    }
}
