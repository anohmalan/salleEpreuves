using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalleEpreuves
{
    public class Salle
    {
        public string? Nom { get; set; }

        public Porte Porte { get; protected set; }

        public Salle() { Nom = GetType().Name; }
    }
}
