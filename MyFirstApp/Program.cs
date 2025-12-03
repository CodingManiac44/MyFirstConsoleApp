using System;

class Program
{
     static void Main()
    {
        Console.WriteLine("hello sabbir from c#");
        Console.Write("enter your name \n");
        String name=Console.ReadLine();
        Console.WriteLine("Hello "+name);
        Console.WriteLine(Add(5,7));
    }
    static int Add(int a,int b)
    {
        return a+b;
    }
}
