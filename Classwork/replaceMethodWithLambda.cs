
using System.Linq.Expressions;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

public delegate void  A();
public class ReplaceMethodWithLambda
{

    public static void methodExample()
    {
        System.Console.WriteLine("hello i am from method ");
    }
    public static void Main(string [] args)
    {
        methodExample();
        A a = ()=>{System.Console.WriteLine("Hello i am from lambda function");};

        a();
    }
}