using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace magenement_system
{
    internal class UserManager
    {
        // القائمة التي ستحفظ الموظفين في الذاكرة (مؤقتاً)
        private List<User> _users = new List<User>();

        public UserManager()
        {
            // عند تشغيل النظام لأول مرة، يجب أن يكون هناك مدير افتراضي للدخول
            _users.Add(new User
            {
                UserID = 1,
                FullName = "ADMIN",
                Username = "moaaz",
                Password = "123",
                Role = "Admin"
            });
        }

        // 1. وظيفة إضافة موظف جديد
        public string AddUser(User newUser)
        {
            // التأكد من أن اسم المستخدم غير مكرر
            if (_users.Any(u => u.Username == newUser.Username))
            {
                return "erorr: already available!";
            }

            newUser.UserID = _users.Count + 1;
            _users.Add(newUser);
            return "add empolyy sucsses.";
        }

        // 2. وظيفة تعديل بيانات موظف
        public bool UpdateUser(User updatedUser)
        {
            var user = _users.FirstOrDefault(u => u.UserID == updatedUser.UserID);
            if (user != null)
            {
                user.FullName = updatedUser.FullName;
                user.Password = updatedUser.Password;
                user.Role = updatedUser.Role;
                user.IsActive = updatedUser.IsActive;
                return true;
            }
            return false;
        }

        // 3. وظيفة الحصول على كافة الموظفين (لعرضهم في جدول)
        public List<User> GetAllUsers()
        {
            return _users;
        }

        // 4. وظيفة البحث عن موظف بالاسم
        public List<User> SearchUsers(string name)
        {
            return _users.Where(u => u.FullName.Contains(name)).ToList();
        }
    }
}
