using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalleEpreuves
{
    public abstract class Porte
    {
        public bool is_ouverte { get; protected set; } = false;

        public bool is_debarree { get; protected set; } = false;

        // EVENT : encouragements quand on tente de débarrer
        public event EventHandler<string>? PorteEvent;

        public void Notify()
        {
            PorteEvent?.Invoke(this, this.GetType().Name);
        }

        public event EventHandler<string>? OuvreEvent;

        public bool Debarree
        {
            get { return is_debarree; }
            set 
            { 
                is_debarree = value; 

                if (is_debarree)
                {
                    Ouvrir();
                }
            }
        }


        public void Ouvrir()
        {
            if (is_debarree)
            {
                is_ouverte = true;
            }
        }

        public abstract void Debarrer( string phrase);
    }
}
