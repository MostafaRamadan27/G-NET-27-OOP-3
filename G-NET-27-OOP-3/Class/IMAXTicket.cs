using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_OOP_3.Class
{
    internal class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }
        //public bool Is3D
        //{
        //    get
        //    {
               
        //        return Is3D;
        //    }
        //    set
        //    {
        //        Is3D = value;
        //        if (Is3D)
        //        {
        //            //Is3D = true;
        //            Price += 30;
        //        }
        //    }


        //}
        public IMAXTicket(string movieName, decimal price , bool is3D) : base(movieName, is3D ? price + 30 : price)
        {
            Is3D = is3D;
        }
        override public string ToString()
            {
                return $"MovieName {MovieName} Price {Price} PriceAfterTax {PriceAfterTax} TickedId {TickedId} IMax 3D {Is3D}";
        }

    }
}
