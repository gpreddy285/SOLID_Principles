using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID
{
    internal class SRPReports
    {//here single class performs multiple tasks like getreports,printreports,billreports..
     //it breaks the concept of single responsibility principle
        public void getreportsss()
        {
            Console.WriteLine("reports content");
        }
        public void printreportsss()
        {
            Console.WriteLine("print reports");
        }
        public void billreportsss()
        {
            Console.WriteLine("bill generated");
        }
    }
    class getreportss///here each class performs single task it will uphold the concept of SRP
    {
     public void getreports()
        {
            Console.WriteLine("get reports content");
        }
    }
    class printreportss
    {
        public void printreports()
        {
            Console.WriteLine("print reports content");
        }
    }
    class billreportss
    {
        public void billreports()
        {
            Console.WriteLine("bill reports content");
        }
    }
   
}
