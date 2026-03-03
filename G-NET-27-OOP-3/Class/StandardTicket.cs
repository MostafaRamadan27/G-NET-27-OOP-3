using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_OOP_3.Class
{
    internal class StandardTicket : Ticket
    {
        public string? SeatNumber { get; set; }
        public StandardTicket(string movieName, decimal price , string? seatNumber) : base(movieName, price)
        {
            seatNumber = SeatNumber;
        }
        override public string ToString()
        {
            return $"MovieName {MovieName} Price {Price} PriceAfterTax {PriceAfterTax} TickedId {TickedId} SeatNumber {SeatNumber}";
        }
    }
}
