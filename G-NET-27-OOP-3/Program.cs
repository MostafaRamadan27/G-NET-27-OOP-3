using G_NET_27_OOP_3.Class;

namespace G_NET_27_OOP_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region P01 Theoretical Questions

            #region Q1
            // a) Composition RelationShip
            // b) Association Relationship
            // c) inheritance Relationship
            // d) aggregation Relationship
            // e) dependency Relationship
            #endregion

            #region Q2
            //a) yes can be inherit but cant through an object because protected class can  access only in derived class instance not throw the base class 
            // b) protected internal => same assembly OR child anywhere .
            // private protected => child in same assembly only .
            //c) make class cant be inhertied and make method cant be override on it
            // d) yes can be use object from seaked class but cant be inherit from it 
            #endregion
            #endregion


            #region Practical (Extending the Movie Ticket Booking System)
            Cinema cinema = new Cinema("Cineplex");
            cinema.OpenCinema();
            Ticket ticket01 = new StandardTicket("Inception", 120.0m, "A-5");
          
            Ticket ticket02 = new VIPTicket("Avengers", 200.0m, true);
       
            Ticket ticket03 = new IMAXTicket("Avatar", 180.0m, true);
          
            cinema.AddTicket(ticket01);
            cinema.AddTicket(ticket02);
            cinema.AddTicket(ticket03);

            cinema.PrintAllTickets();
            Console.WriteLine("All Ticket");

            Console.WriteLine(Ticket.GetTotalTickets());







            cinema.CloseCinema();

            #endregion
        }
    }
}
