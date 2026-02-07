using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalleEpreuves
{
    public class Spectateurs
    {
        public void ReagirApplaudissements(object? sender, EventArgs e)
        {
            Console.WriteLine("👏👏👏 La foule applaudit à l’arrivée du participant !");
        }

        public void EncouragerPorte(object? sender, string nomPorte)
        {
            Console.WriteLine($"La foule encourage : Ouvre-toi, {nomPorte} !!!");
        }
    }
}
