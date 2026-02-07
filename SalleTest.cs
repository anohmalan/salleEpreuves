using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalleEpreuves
{
    public class SalleTest : Salle
    {
        public SalleTest()
        {
            Porte = new PorteTest();  
            //Nom = "Test";            
        }
    }
}
