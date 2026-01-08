using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace magenement_system
{
    internal class Order
    {
        public int OrderID { get; set; }

        // تاريخ ووقت العملية
        public DateTime OrderDate { get; set; }

        // اسم الزبون (للبحث لاحقاً كما طلبت في المتطلبات)
        public string CustomerName { get; set; }

        // المبلغ الإجمالي النهائي للفاتورة
        public decimal TotalAmount { get; set; }

        // معرف الموظف الذي قام بالعملية (ربط مع كلاس المستخدم)
        public int UserID { get; set; }

        // علاقة: الفاتورة الواحدة تحتوي على عدة أسطر (تفاصيل)
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }

        public Order()
        {
            OrderDate = DateTime.Now; // تعيين الوقت الحالي تلقائياً
            OrderDetails = new List<OrderDetail>();
        }
    }
}
