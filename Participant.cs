using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalleEpreuves
{
    public class Participant : IRepondreEpreuveSalles
    {
        public string Nom { get; set; }
        public Participant(string nom) 
        {
            Nom = nom;
        } 
        public Salle? SalleCourante { get; set; } = null;
        public void Epreuve_SalleDelegue(Salle salle)
        {
            SalleDelegue salleDelegue = (SalleDelegue)salle;
            Hibou hibou = salleDelegue.Hibou;
            PorteDelegue porte = new PorteDelegue();

            Console.WriteLine($"Je fais l'epreuve {salle.Nom} \n");
            Action d1 = salleDelegue.fct1;
            hibou.Executer(d1);
            Action d2 = salleDelegue.fct2;
            hibou.Executer(d2);

            // 2. Ajoute " de salle"
            string s3 = hibou.Executer(salleDelegue.fct3);
            hibou.Executer<string>(salleDelegue.fct4, s3);

            // 3. Ajoute " Delegue"
            string s5 = hibou.Executer(salleDelegue.fct5);
            hibou.Executer<string>(salleDelegue.fct4, s5);

            // 4. Ajoute " ouvre-toi"
            string s6 = hibou.Executer(salleDelegue.fct6);
            hibou.Executer<string>(salleDelegue.fct4, s6);

            // 5. Récupérer nombre (5)
            int nombre = hibou.Executer(salleDelegue.fct7);

            // 6. Ajouter nombre à la phrase
            string finalPhrase = hibou.Executer(() => salleDelegue.fct8(nombre));

            // 7. Tenter de débarrer la porte
            salleDelegue.Porte.Debarrer(finalPhrase);
        }
        public void Epreuve_SalleException(Salle salle)
        {

            SalleException se = salle as SalleException;

            foreach (var elem in se.ListeElements)
            {
                try
                {
                    se.Porte.Debarrer(elem);
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"le nombre {elem} est {ex.ParamName}");
                }
                catch (FormatException)
                {
                    Console.WriteLine($"La lettre {elem} ne débarre pas la porte");
                }
                catch (AccessViolationException)
                {
                    Console.WriteLine("   Porte exeption s'ouvre !");
                    Console.WriteLine($"Le nombre {elem} a débarré la porte");
                    break; 
                }

                if (se.Porte.Debarree)
                {
                    break;
                }
                else
                    {
                        se.Porte.PorteEvent += EncouragerPorte;
                }
            }


    }
            
        
    private void EncouragerPorte(object? sender, string e)
    {
        Console.WriteLine($"foule : Allez ouvre la PorteExeption 👏👏👏  !!!");
    }

public void Epreuve_SalleTest(Salle salle)
        {
            //SalleTest st = salle as SalleTest;
            //Console.WriteLine("Salut");
            //st.Porte.Notify();
        }
    }
}
