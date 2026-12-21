using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models
{

    /// Остаток определённого товара в конкретном магазине.

    public class StockItem
    {
        public int StoreId { get; set; }

        public int ProductId { get; set; }

        public decimal Quantity { get; set; }

        public decimal MinimumQuantity { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}

