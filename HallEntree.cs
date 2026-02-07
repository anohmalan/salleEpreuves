using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SalleEpreuves
{
    public class HallEntree
    {
        private Participant? participant = null;
        public List<Salle?>? salles = null;
        public Spectateurs? Spectateurs { get; set; } = new Spectateurs();
        public EventHandler ApplaudissementsEvent;
        public HallEntree()
        {
            salles = new List<Salle?>()
             {  
                new SalleTest(),
                new SalleDelegue(),
                new SalleException()
             };
        }

        public void EntreeParticipant(Participant? participant)
        {

            Console.WriteLine(participant.Nom + " est notre participant!");
            this.participant = participant;

            ApplaudissementsEvent?.Invoke(this, EventArgs.Empty);

            Console.WriteLine("Les épreuves commencent!");
            System.Threading.Thread.Sleep(2000);
            foreach (var salle in salles)

            {// ici appel de la méthode selon le nom de la salle a traiter
                Console.WriteLine();

                Console.WriteLine(" vers la " + salle.Nom);
                Console.WriteLine("_____________________________");
                Console.WriteLine();
                string methodeName = "Epreuve_" + salle.Nom;
                MethodInfo m = participant.GetType().GetMethod(methodeName);
                //m.Invoke(salle);

                m.Invoke(participant, new object[] { salle });

                System.Threading.Thread.Sleep(2000);
            }

        }
    }
}
