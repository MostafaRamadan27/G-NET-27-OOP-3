using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_OOP_3.Class
{
    internal class Ticket
    {
        private decimal _price;
        private static int _counter = 0;
        public Ticket(string movieName, decimal price)
        {
            MovieName = movieName;
            Price = price;
            TickedId = ++_counter;
        }

        public string MovieName { get; set; }
        public int TickedId { get; }
        public decimal Price {
            get { return _price; }

            set {
                if (value > 0 )
                {
                     _price = value;
                    return;
                }
                Console.WriteLine("Price must be greater than 0");
            }
        
        }

        public decimal PriceAfterTax => Price +=  Price * 0.14m;
         public static int GetTotalTickets()
        {
            return _counter;
        }
        public override string ToString()
        {
            return $"MovieName {MovieName} Price {Price} PriceAfterTax {PriceAfterTax} TickedId {TickedId}";
            
        }

      
    }
}
