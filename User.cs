using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace magenement_system
{
    internal class User
    {
        public int UserID { get; set; }

        // الاسم الكامل للموظف
        public string FullName { get; set; }

        // اسم المستخدم لتسجيل الدخول
        public string Username { get; set; }

        // كلمة المرور (يفضل برمجياً تشفيرها لاحقاً)
        public string Password { get; set; }

        // الدور: هل هو (Admin) أم (Staff)؟
        public string Role { get; set; }

        // حالة الحساب: هل الموظف نشط أم معطل؟
        public bool IsActive { get; set; }

        // مشيد لتعيين القيم الافتراضية
        public User()
        {
            IsActive = true; // الموظف نشط تلقائياً عند الإضافة
            Role = "Staff"; // الدور الافتراضي هو موظف
        }
    }
}
