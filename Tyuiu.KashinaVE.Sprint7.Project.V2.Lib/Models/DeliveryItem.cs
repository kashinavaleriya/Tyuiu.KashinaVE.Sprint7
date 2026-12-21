using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models
{

    /// Отдельный товар в составе поставки.

    public class DeliveryItem
    {
        public int Id { get; set; }

        public int DeliveryId { get; set; }

        public int ProductId { get; set; }

        public decimal Quantity { get; set; }

        public decimal PurchasePrice { get; set; }

        public DateTime? ExpirationDate { get; set; }

        public decimal RemainingQuantity { get; set; }
    }
}

