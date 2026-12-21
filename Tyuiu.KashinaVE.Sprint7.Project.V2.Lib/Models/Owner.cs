using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models
{

    /// Информация о владельце магазинов.

    public class Owner
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public decimal Capital { get; set; }
    }
}

