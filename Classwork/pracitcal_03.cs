using System;

public class DelegateExample
{
    public delegate void MyDelegate(string message);

    public static void DisplayMessage(string msg)
    {
        Console.WriteLine("Message: " + msg);
    }

    public static void Greet(string name)
    {
        Console.WriteLine("Hello Good morning : "+name);
    }

    public static void Main()
    {
        MyDelegate del = DisplayMessage;
        del+= Greet;

        // del -= DisplayMessage;
        del("Rohan");
    }
}