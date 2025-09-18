using System;
using System.Runtime.InteropServices;

abstract class C1
{
     public abstract void M1();
    public virtual void M2()
    {
        Console.WriteLine("I am method 2");
    }

    
}
class C2 : C1
{
public override void M1()
    {
        Console.WriteLine("Im an overridden method");
    }
}
class C3 : C2
{
    public override void M2()
    {
        Console.WriteLine("Im virtual method m2");
    }
}
class Program
{
    static void Main()
    {
        C3 obj = new C3();
        obj.M1();
        obj.M2();
    }
}

