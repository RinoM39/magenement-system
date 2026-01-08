using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace magenement_system
{
    internal class Category
    {
        public int CategoryID { get; set; }

        // اسم التصنيف (مثلاً: إلكترونيات، قرطاسية)
        public string CategoryName { get; set; }

        // علاقة: التصنيف الواحد قد يحتوي على قائمة من المنتجات
        // سنحتاجها لاحقاً عند التعامل مع قواعد البيانات المتقدمة (Entity Framework)
        public virtual ICollection<Product> Products { get; set; }

        // "Constructor" المشيد: لتهيئة القائمة عند إنشاء كائن جديد
        public Category()
        {
            Products = new HashSet<Product>();
        }
    }
}
