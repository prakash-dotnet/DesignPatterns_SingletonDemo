using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns_SingletonDemo
{
    internal class Singleton
    {
        // Step 1: Private static variable to hold the single instance
        private static Singleton _instance = null;

        // Step 2: Private constructor so no one can create object directly
        private Singleton()
        {
            Console.WriteLine("Singleton Instance Created!");
        }

        // Step 3: Public static method to provide global access
        public static Singleton CreateInstance()
        {
               if (_instance == null)   // Lazy initialization
                {
                    _instance = new Singleton();
                }
                return _instance;
        }

        // Example method
        public void ShowMessage(string msg)
        {
            Console.WriteLine($"Message from Singleton: {msg}");
        }
    }
}
