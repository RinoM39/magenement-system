using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace magenement_system
{
    internal class ShoppingCart
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();

        // إجمالي مبلغ السلة بالكامل
        public decimal GrandTotal => Items.Sum(i => i.SubTotal);

        // وظيفة إضافة منتج للسلة
        public void AddItem(Product product, int qty)
        {
            var existingItem = Items.FirstOrDefault(i => i.ProductID == product.ProductID);

            if (existingItem != null)
            {
                // إذا كان المنتج موجوداً مسبقاً، نزيد الكمية فقط
                existingItem.Quantity += qty;
            }
            else
            {
                // إذا كان جديداً، نضيفه للقائمة
                Items.Add(new CartItem
                {
                    ProductID = product.ProductID,
                    ProductName = product.ProductName,
                    Quantity = qty,
                    UnitPrice = product.SalesPrice
                });
            }
        }

        // وظيفة حذف عنصر من السلة
        public void RemoveItem(int productId)
        {
            Items.RemoveAll(i => i.ProductID == productId);
        }

        // تفريغ السلة بالكامل
        public void Clear()
        {
            Items.Clear();
        }
    }
}
