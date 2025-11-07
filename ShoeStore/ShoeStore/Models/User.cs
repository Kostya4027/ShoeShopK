using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoeStore.Models
{
    public class User
    {
        public int UserID { get; set; }

        public string FullName { get; set; } = string.Empty;

        // Роль. Инициализируем "Гость" по умолчанию.
        public string Role { get; set; } = "Гость";

        // Статический экземпляр для Гостя. Всегда возвращает не-null объект.
        public static User GuestUser { get; } = new User
        {
            UserID = 0,
            FullName = "Гость",
            Role = "Гость"
        };
    }
}
