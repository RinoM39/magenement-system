using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace magenement_system
{
    internal class SalesManager
    {
        // قائمة لتخزين كافة الفواتير التي تمت
        private List<Order> _allOrders = new List<Order>();
        private WarehouseManager _warehouse;

        public SalesManager(WarehouseManager warehouse)
        {
            _warehouse = warehouse; // نحتاج المستودع لخصم الكميات عند البيع
        }

        // 1. وظيفة إتمام عملية البيع (Checkout)
        public string ProcessSale(ShoppingCart cart, string customerName, int userId)
        {
            if (cart.Items.Count == 0) return "basket empty!";

            // أ- إنشاء رأس الفاتورة
            Order newOrder = new Order
            {
                OrderID = _allOrders.Count + 1,
                OrderDate = DateTime.Now,
                CustomerName = customerName,
                TotalAmount = cart.GrandTotal,
                UserID = userId
            };

            // ب- تحويل عناصر السلة إلى تفاصيل فاتورة دائمة
            foreach (var item in cart.Items)
            {
                // خصم الكمية من المستودع
                bool stockUpdated = _warehouse.UpdateStock(item.ProductID, -item.Quantity);

                if (!stockUpdated)
                    return $"erorr:contete not availalobl {item.ProductName}";

                newOrder.OrderDetails.Add(new OrderDetail
                {
                    DetailID = newOrder.OrderDetails.Count + 1,
                    ProductID = item.ProductID,
                    QuantitySold = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    OrderID = newOrder.OrderID
                });
            }

            _allOrders.Add(newOrder);
            cart.Clear(); // تفريغ السلة بعد النجاح
            return "operation successful!";
        }

        // 2. وظيفة حساب الأرباح لفترة معينة (تقارير المدير)
        public decimal CalculateProfit(DateTime startDate, DateTime endDate)
        {
            // نأخذ الفواتير ضمن التاريخ المحدد
            var ordersInPeriod = _allOrders.Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate);

            decimal totalProfit = 0;

            foreach (var order in ordersInPeriod)
            {
                foreach (var detail in order.OrderDetails)
                {
                    // نحتاج سعر الشراء من المستودع لحساب الربح الصافي
                    var product = _warehouse.GetAllProducts().FirstOrDefault(p => p.ProductID == detail.ProductID);
                    if (product != null)
                    {
                        decimal unitProfit = detail.UnitPrice - product.PurchasePrice;
                        totalProfit += unitProfit * detail.QuantitySold;
                    }
                }
            }
            return totalProfit;
        }

        // 3. الحصول على كافة الفواتير (للبحث والمراجعة)
        public List<Order> GetAllOrders() => _allOrders;
    }
}

