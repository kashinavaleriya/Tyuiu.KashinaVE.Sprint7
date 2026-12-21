using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models
{

    /// Информация о товаре.

    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string Unit { get; set; } = string.Empty;

        public decimal PurchasePrice { get; set; }

        public decimal RetailPrice { get; set; }
    }
}

