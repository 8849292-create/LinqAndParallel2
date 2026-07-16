using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LinqAndParallel2
{
    public class Device
    {
        public string Name { get; set; }
        public string Company { get; set; }
        public int Price { get; set; }

        public override string ToString()
        {
            return $" {Name}, {Company}, {Price}";
        }
    }
    //------------------------------------------
    public class Phone
    {
        public string Name { get; set; }
        public string Company { get; set; }
        public int Price { get; set; }
        public DateTime Year { get; set; }

        public override string ToString()
        {
            return $" \n - {Name}, {Company} - {Price} $, выпуск: {Year: yyyy, MM, dd}";
        }
    }
}
