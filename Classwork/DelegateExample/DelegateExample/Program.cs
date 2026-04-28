namespace DelegateExample
{
    internal class Program
    {

        public delegate void del();
        //event demoEvent MyEvent(); wrong syntax

        event demoDelegate MyEvent;
        public void greet()
        {
            Console.WriteLine("Hacker bhai ...");
        }

        
        static void Main(string[] args)
        {

            Program p = new Program();

            del d = new del(p.greet);
            d += greet;

            
       
            Console.WriteLine("Hello, World!");




            // event cs is a notifiaction technique

            // event allows object to communicate with each other by sending signals when something instresting event is accorded
            // delegate can be called directly 
            // event cannot be called directly out side the class 
            // no strict in delegate 
            // stricted access in event 
            // less safe delegate 
            //more safe 
            // it is method reference 
            // it is notification machiniusm


          
        }
    }
}
