using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models
{
    /// Информация о продаже.
    public class Sale
    {
        public int Id { get; set; }

        public DateTime DateTime { get; set; }

        public int StoreId { get; set; }

        public decimal TotalAmount { get; set; }
    }
}

