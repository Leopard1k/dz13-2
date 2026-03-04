using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp2.baseEntity
{
    public class armor
    {
        string Name;
        int Price;
        int Defence;
        public armor(string Name, int Price, int Defence)
        {
            this.Name = Name;
            this.Price = Price;
            this.Defence = Defence;
        }
    }
}
