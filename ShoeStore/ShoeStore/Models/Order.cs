using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoeStore.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public string Articul { get; set; } // Это поле из ТЗ, не ProductID
        public string OrderStatus { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int PickupPointID { get; set; } // FK
        public string PickupCode { get; set; }
        public string UserFullName { get; set; }
    }
}
