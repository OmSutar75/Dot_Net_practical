using System.Collections.Generic;

public class CollectionSortingExample
{


    public static void Main(string [] args)
    {
        List<int> l = new List<int>();

        l.Add(10);
        l.Add(50);
        l.Add(60);
        l.Add(40);
        l.Add(30);
        l.Add(5);

        l.Sort((a,b)=> a.CompareTo(b));
        foreach(int i in l)
        {
            System.Console.WriteLine(i);
        }
    }
}