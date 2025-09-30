using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns_SingletonDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Both s1 and s2 return the same instance
            Singleton s1 = Singleton.CreateInstance();
            Singleton s2 = Singleton.CreateInstance();

            s1.ShowMessage("Hello from s1");
            s2.ShowMessage("Hello from s2");

            if(Object.ReferenceEquals(s1, s2))
            {
                Console.WriteLine("Both are the same instance");
            }
            else
            {
                Console.WriteLine("Different instances");
            }
                
        }
    }
}
