using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models
{

    /// Информация о поставке товаров.

    public class Delivery
    {
        public int Id { get; set; }

        public DateTime Date { get; set; }

        public int SupplierId { get; set; }

        public int StoreId { get; set; }

        public string Status { get; set; } = "Ожидается";
    }
}

