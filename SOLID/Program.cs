using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SRPReports sp = new SRPReports();
            sp.getreportsss();
            sp.printreportsss();
            sp.billreportsss();
            getreportss gr = new getreportss();
            gr.getreports();
            printreportss pr = new printreportss();
            pr.printreports();
            billreportss br = new billreportss();
            br.billreports();

        }
    }
}
