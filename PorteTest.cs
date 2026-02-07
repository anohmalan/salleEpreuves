using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalleEpreuves
{
    public class PorteTest : Porte
    {
        public override void Debarrer(string numPorte)
        {
            Notify();
        }
    }
}
