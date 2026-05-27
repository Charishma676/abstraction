using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace abstraction
{ 
    abstract class  AbstractClass
    {
        public void start()
        {
            Console.WriteLine("Start the class ");
        }
        public void Resume()
        {
            Console.WriteLine("Resume the class");
        }
        public void Display()
        {
            Console.WriteLine("Welcome");
        }
        public abstract void End();
        
        }
    class DerivedClass : AbstractClass
    {
        public override void End()
        {
            Console.WriteLine("Sessions has End ");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            AbstractClass obj = new DerivedClass();
            obj.Display();
            obj.start();
            obj.Resume();
            obj.End();
        }
    }
}
