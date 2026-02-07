namespace SalleEpreuves
{
    public class Program
    {
        static void Main(string[] args)
        {
            HallEntree hall = new HallEntree();
            Participant participant = new Participant("Gims");

            hall.ApplaudissementsEvent += hall.Spectateurs.ReagirApplaudissements;

            foreach (var salle in hall.salles)
            {
                if (salle?.Porte != null)
                    salle.Porte.OuvreEvent += hall.Spectateurs.EncouragerPorte;
            }

            hall.EntreeParticipant(participant);
        }
    }
}
