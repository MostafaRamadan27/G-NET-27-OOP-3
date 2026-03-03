using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_OOP_3.Class
{
    internal class VIPTicket : Ticket
    {
        public bool loungAccess { get; set; }
        public decimal ServiceFee { get; } = 50;
       public VIPTicket(string movieName, decimal price, bool loungAccess) : base(movieName, price)
        {
            price = price + ServiceFee;
            loungAccess = loungAccess;

        }
        override public string ToString()
        {
            return $"MovieName {MovieName} Price {Price} PriceAfterTax {PriceAfterTax} TickedId {TickedId} lounge {loungAccess} ServiceFee {ServiceFee}";
        }

    }
}
