using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalleEpreuves
{
    public class PorteDelegue : Porte
    {
        private string phrase = "Porte de salle Delegue ouvre-toi 5";

        // faire Débarrer 
        public override void Debarrer(string la_phrase)
        {
            Notify();
            if (la_phrase == phrase)
            {
                is_debarree = true;
                Console.WriteLine(phrase);
                Ouvrir();
            }
        }

    }
}
