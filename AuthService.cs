using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace magenement_system
{
    internal class AuthService
    {
        // هذه الخاصية ستخزن بيانات المستخدم الذي نجح في تسجيل الدخول حالياً
        // لكي نعرف في أي شاشة بالبرنامج من هو المستخدم الحالي
        public static User CurrentUser { get; private set; }

        // دالة التحقق من تسجيل الدخول
        // تأخذ اسم المستخدم وكلمة المرور وقائمة المستخدمين الموجودين في النظام
        public static bool Login(string username, string password, List<User> allUsers)
        {
            // البحث عن مستخدم يطابق الاسم وكلمة المرور ويكون حسابه نشطاً
            var user = allUsers.FirstOrDefault(u =>
                u.Username == username &&
                u.Password == password &&
                u.IsActive);

            if (user != null)
            {
                CurrentUser = user; // حفظ بيانات المستخدم الحالي
                return true; // نجاح الدخول
            }

            return false; // فشل الدخول
        }

        // دالة تسجيل الخروج
        public static void Logout()
        {
            CurrentUser = null;
        }

        // دالة مساعدة للتأكد هل المستخدم الحالي مدير؟
        public static bool IsAdmin()
        {
            return CurrentUser != null && CurrentUser.Role == "Admin";
        }
    }
}
