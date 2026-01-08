using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace magenement_system
{
    internal class WarehouseManager
    {
        // قوائم التخزين المؤقت في الذاكرة
        private List<Category> _categories = new List<Category>();
        private List<Product> _products = new List<Product>();

        public WarehouseManager()
        {
            // إضافة تصنيفات تجريبية لتسهيل الاختبار
            _categories.Add(new Category { CategoryID = 1, CategoryName = "fast food" });
        }

        // --- إدارة التصنيفات ---

        public void AddCategory(string name)
        {
            int newId = _categories.Count > 0 ? _categories.Max(c => c.CategoryID) + 1 : 1;
            _categories.Add(new Category { CategoryID = newId, CategoryName = name });
        }

        public List<Category> GetCategories() => _categories;

        // --- إدارة المنتجات ---

        public string AddProduct(Product newProduct)
        {
            // التأكد من عدم تكرار اسم المنتج
            if (_products.Any(p => p.ProductName == newProduct.ProductName))
            {
                return "erorr:prodact alredy avalibol!";
            }

            newProduct.ProductID = _products.Count > 0 ? _products.Max(p => p.ProductID) + 1 : 1;
            _products.Add(newProduct);
            return "sucsses add prodact.";
        }

        // تحديث الكمية (زيادة عند الشراء أو نقص عند البيع)
        public bool UpdateStock(int productId, int amount)
        {
            var product = _products.FirstOrDefault(p => p.ProductID == productId);
            if (product != null)
            {
                // التأكد من أن الكمية لا تصبح سالبة
                if (product.Quantity + amount < 0) return false;

                product.Quantity += amount;
                return true;
            }
            return false;
        }

        public List<Product> GetAllProducts() => _products;

        // البحث عن منتجات حسب التصنيف
        public List<Product> GetProductsByCategory(int categoryId)
        {
            return _products.Where(p => p.CategoryID == categoryId).ToList();
        }

        public Product GetProductById(int id)
        {
            // نبحث عن أول منتج يطابق الـ ID الممرر
            return _products.FirstOrDefault(p => p.ProductID == id);
        }

        public Category GetCategoryById(int id)
        {
            // نبحث في قائمة التصنيفات عن أول تصنيف يطابق المعرف المرسل
            return _categories.FirstOrDefault(c => c.CategoryID == id);
        }
    }
}
