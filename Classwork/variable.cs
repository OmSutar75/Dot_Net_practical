using System;
 namespace Hello
{
    public class Variable
    {
        public static void Main(string [] args)
        {
            string name = "Hacker Om";
            Console.WriteLine(name);
            int myNum = 15;
            Console.WriteLine(myNum);

            myNum = 20; // myNum is now 20
            Console.WriteLine(myNum);

            double myDoubleNum = 5.99D;
            Console.WriteLine(myDoubleNum);
            char myLetter = 'D';
            Console.WriteLine(myLetter);
            bool myBool = true;
            Console.WriteLine(myBool);
            string myText = "Hello";
            Console.WriteLine(myText);

            const int cNum = 15;
            // cNum = 20;   --> Give Error
            System.Console.WriteLine(cNum);
        }
    }
}