
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace magenement_system
{
    internal class Program
    {

        // تعريف كلاسات الإدارة بشكل ثابت لتبقى البيانات محفوظة طوال عمل البرنامج
        static WarehouseManager warehouse = new WarehouseManager();
        static UserManager userManager = new UserManager();
        static SalesManager salesManager = new SalesManager(warehouse);

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // لدعم اللغة العربية في الكونسول

            while (true)
            {
                Console.Clear();
                Console.WriteLine("===MENEGEMENT SYSTEM  ===");

                // 1. مرحلة تسجيل الدخول
                if (AuthService.CurrentUser == null)
                {
                    ShowLoginMenu();
                }
                else
                {
                    // 2. مرحلة القائمة الرئيسية بعد الدخول
                    ShowMainMenu();
                }
            }
        }

        static void ShowLoginMenu()
        {
            Console.WriteLine("1. LOGIN IN");
            Console.WriteLine("2. EXIT");
            Console.Write(" CHOOSE THE OPERATION NUMBER : ");

            string choice = Console.ReadLine();
            if (choice == "1")
            {
                Console.Write(" USER NAME: ");
                string user = Console.ReadLine();
                Console.Write(" PASSWORD: ");
                string pass = Console.ReadLine();

                if (AuthService.Login(user, pass, userManager.GetAllUsers()))
                {
                    Console.WriteLine($"WELCOM {AuthService.CurrentUser.FullName}");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("ERROR WITH LOGIN DATE PRESS ANY KEY TO TRY AGAIN .");
                    Console.ReadKey();
                }
            }
            else if (choice == "2") { Environment.Exit(0); }
        }

        static void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine($"CURRENT USER: {AuthService.CurrentUser.FullName} [{AuthService.CurrentUser.Role}]");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine("1.ITEM MANAGEMENT (Categories)");
            Console.WriteLine("2. ITEM PRODUCT (Products)");
            Console.WriteLine("3. POINT OF SALE (POS)");

            // ميزة المدير فقط
            if (AuthService.IsAdmin())
            {
                Console.WriteLine("4. EMPLOYEE MANAGEMENT (Users)");
                Console.WriteLine("5. PROFIT REPOT  (Profit Report)");
            }

            Console.WriteLine("6. LOGOFF ");
            Console.Write("\n CHOOSE THE PROCESS REQUIRD : ");

            HandleMenuChoice(Console.ReadLine());
        }

        static void ManageCategories()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("--- ITEM MANAGEMENT ---");
                Console.WriteLine("1. VIEW ALL ITEM ");
                Console.WriteLine("2. ADDING A NEW ITEM  ");
                Console.WriteLine("3. BACK TO THE MAIN MENU  ");
                Console.Write("CHOOSE: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        var cats = warehouse.GetCategories();
                        Console.WriteLine("\n LIST OF EXISTING ITEM  :");
                        foreach (var c in cats)
                        {
                            Console.WriteLine($"[ID: {c.CategoryID}] - {c.CategoryName}");
                        }
                        Console.WriteLine("\n PRESS ANY KEY TO RETURN..");
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.Write("ENTER THE NAME OF THE NEW ITEM: ");
                        string name = Console.ReadLine();
                        warehouse.AddCategory(name);
                        Console.WriteLine(" ADDED SUCCESSFULLY, PRESS ANY KEY...");
                        Console.ReadKey();
                        break;

                    case "3":
                        back = true;
                        break;
                }
            }
        }

        static void ShowPOS()
        {
            ShoppingCart cart = new ShoppingCart();
            bool finishing = false;

            while (!finishing)
            {
                Console.Clear();
                Console.WriteLine("--- sale watch(POS) ---");
                Console.WriteLine($" now actor: {AuthService.CurrentUser.FullName}");
                Console.WriteLine("-----------------------");

                // عرض محتويات السلة الحالية
                if (cart.Items.Count > 0)
                {
                    Console.WriteLine("now basket:");
                    foreach (var item in cart.Items)
                    {
                        Console.WriteLine($"- {item.ProductName} x{item.Quantity} | الإجمالي: {item.SubTotal}");
                    }
                    Console.WriteLine($"total: {cart.GrandTotal}");
                    Console.WriteLine("-----------------------");
                }

                Console.WriteLine("1. Add product :");
                Console.WriteLine("2. confirm the sale and invois");
                Console.WriteLine("3. Exite");
                Console.Write("choose: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write(" Add Id product: ");
                        int pId = int.Parse(Console.ReadLine());
                        var product = warehouse.GetProductById(pId);

                        if (product != null && product.Quantity > 0)
                        {
                            Console.Write($"Add quantity available {product.Quantity}): ");
                            int qty = int.Parse(Console.ReadLine());

                            if (qty <= product.Quantity)
                            {
                                cart.AddItem(product, qty);
                                Console.WriteLine("succsefuly");
                            }
                            else { Console.WriteLine("un available quntity !"); }
                        }
                        else { Console.WriteLine("prudact does not exist or quntity is insufficinet!"); }
                        Console.ReadKey();
                        break;

                    case "2":
                        if (cart.Items.Count == 0) { Console.WriteLine("basket is empty !"); Console.ReadKey(); break; }

                        Console.Write(" actor name : ");
                        string customer = Console.ReadLine();

                        // إرسال السلة لمدير المبيعات لمعالجتها
                        string result = salesManager.ProcessSale(cart, customer, AuthService.CurrentUser.UserID);
                        Console.WriteLine(result);
                        Console.ReadKey();
                        finishing = true; // العودة للقائمة الرئيسية بعد البيع
                        break;

                    case "3":
                        finishing = true;
                        break;
                }
            }
        }


        static void ManageProducts()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("--- ITEM PRODUCT  ---");
                Console.WriteLine("1.  VIEW ALL PRODUCT ");
                Console.WriteLine("2. ADDED NEW PRODUCT  ");
                Console.WriteLine("3. BACK TO THE MAIN MENU  ");
                Console.Write("CHOOSE: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        var products = warehouse.GetAllProducts();
                        Console.WriteLine("\n LIST OF PRODUCT IN TNE WAREHOUSE :");
                        Console.WriteLine("{0,-5} {1,-15} {2,-10} {3,-10} {4,-10}", "ID", "NAME", "QUANTITY", "PRICE", "CATEGORY");
                        foreach (var p in products)
                        {
                            // جلب اسم التصنيف باستخدام الـ ID
                            var cat = warehouse.GetCategories().FirstOrDefault(c => c.CategoryID == p.CategoryID);
                            string catName = cat != null ? cat.CategoryName : "UNLIMITES ";

                            Console.WriteLine("{0,-5} {1,-15} {2,-10} {3,-10} {4,-10}",
                                p.ProductID, p.ProductName, p.Quantity, p.SalesPrice, catName);
                        }
                        Console.WriteLine("\nPRESS ANY KEY TO RETURN...");
                        Console.ReadKey();
                        break;

                    case "2":
                        // أولاً: عرض الأصناف ليختار منها
                        var categories = warehouse.GetCategories();
                        if (categories.Count == 0)
                        {
                            Console.WriteLine(" ERROR YOU MUST ADD A RATING BEFORE ADDING A PRODUCT!");
                            Console.ReadKey();
                            break;
                        }

                        Console.WriteLine("\nCHOOSE A PRODUCT CLASSIFICATION:");
                        foreach (var c in categories) Console.WriteLine($"{c.CategoryID}. {c.CategoryName}");
                        int catId = int.Parse(Console.ReadLine());

                        // ثانياً: إدخال بيانات المنتج
                        Product pNew = new Product();
                        pNew.CategoryID = catId;
                        Console.Write("PRODUCT NAME : "); pNew.ProductName = Console.ReadLine();
                        Console.Write("PURCHASING PRICE : "); pNew.PurchasePrice = decimal.Parse(Console.ReadLine());
                        Console.Write("SALE PRICE  : "); pNew.SalesPrice = decimal.Parse(Console.ReadLine());
                        Console.Write("INITIALY QUANTITY : "); pNew.Quantity = int.Parse(Console.ReadLine());

                        string result = warehouse.AddProduct(pNew);
                        Console.WriteLine(result);
                        Console.ReadKey();
                        break;

                    case "3":
                        back = true;
                        break;
                }
            }
        }

        static void ShowProfitReport()
        {
            Console.Clear();
            Console.WriteLine("--- werehouse profits report ---");

            try
            {
                Console.Write("add hestory start (yyyy-mm-dd): ");
                DateTime start = DateTime.Parse(Console.ReadLine());

                Console.Write("add hestory end (yyyy-mm-dd): ");
                DateTime end = DateTime.Parse(Console.ReadLine());

                // استدعاء دالة حساب الأرباح من كلاس SalesManager
                decimal profit = salesManager.CalculateProfit(start, end);

                Console.WriteLine("\n-------------------------------");
                Console.WriteLine($"gross net profit for the specified period: {profit:C}");
                Console.WriteLine("-------------------------------");

                // عرض ملخص سريع لعدد الفواتير
                int orderCount = salesManager.GetAllOrders()
                    .Count(o => o.OrderDate >= start && o.OrderDate <= end);
                Console.WriteLine($"namber of operation carried out: {orderCount}");
            }
            catch (Exception)
            {
                Console.WriteLine("خطأ: please enter data correct format (day-month-yare)");
            }

            Console.WriteLine("\nclike any key to retern...");
            Console.ReadKey();
        }

        static void ManageUsers()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("--- employee accounts management ---");
                Console.WriteLine("1. viwe the list of employees");
                Console.WriteLine("2. add new employees");
                Console.WriteLine("3. اbakc list main");
                Console.Write("choose: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        var users = userManager.GetAllUsers();
                        Console.WriteLine("\nemployees list:");
                        Console.WriteLine("{0,-5} {1,-15} {2,-10} {3,-10}", "ID", "all name", "user", "validity");
                        foreach (var u in users)
                        {
                            string status = u.IsActive ? "" : "(erorr)";
                            Console.WriteLine("{0,-5} {1,-15} {2,-10} {3,-10} {4}",
                                u.UserID, u.FullName, u.Username, u.Role, status);
                        }
                        Console.WriteLine("\nclike the butten to back...");
                        Console.ReadKey();
                        break;

                    case "2":
                        User newUser = new User();
                        Console.Write("all name: "); newUser.FullName = Console.ReadLine();
                        Console.Write("user name: "); newUser.Username = Console.ReadLine();
                        Console.Write("passorde: "); newUser.Password = Console.ReadLine();
                        Console.Write("validity (Admin / Cashier): "); newUser.Role = Console.ReadLine();

                        string msg = userManager.AddUser(newUser);
                        Console.WriteLine(msg);
                        Console.ReadKey();
                        break;

                    case "3":
                        back = true;
                        break;
                }
            }
        }

        // دالة بسيطة لعرض رسالة خطأ في الصلاحية
        static void UnauthorizedMessage()
        {
            Console.WriteLine("sore tise feature is available to the system head only!");
            Console.ReadKey();
        }

        static void HandleMenuChoice(string choice)
        {
            switch (choice)
            {
                case "1":
                    ManageCategories();
                    break;
                case "2":
                    ManageProducts();
                    break;
                case "3":
                    ShowPOS();
                    break;
                case "4":
                    // التأكد من الصلاحية قبل الاستدعاء
                    if (AuthService.IsAdmin())
                    {
                        ManageUsers();
                    }
                    else
                    {
                        UnauthorizedMessage();
                    }
                    break;
                case "5":
                    if (AuthService.IsAdmin())
                    {
                        ShowProfitReport();
                    }
                    else
                    {
                        UnauthorizedMessage();
                    }
                    break;
                case "6":
                    AuthService.Logout();
                    Console.WriteLine("loge out...");
                    Console.ReadKey();
                    break;
                default:
                    Console.WriteLine("wrong choice,try again.");
                    Console.ReadKey();
                    break;
            }
        }

    }
}
