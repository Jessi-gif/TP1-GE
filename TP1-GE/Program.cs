using System.Text.RegularExpressions;

namespace TP1_GE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*  bool ageValide = false;
              Console.WriteLine("DONNER VOTRE NOM:");
              string nom = Console.ReadLine();
              while(ageValide == false)
              {

                  Console.WriteLine("DONNER VOTRE age:");
                  try
                  {
                    int age =Int32.Parse(Console.ReadLine());
                    Console.WriteLine("Bonjour " +nom +",vous avez "+age+" ans");
                   Console*/

            Capteur capteur1 = new Capteur(1, "thermomètre1", "temperature", "c", 100);
            Capteur capteur2 = new Capteur(2, "tensiomètre", "tension", "v", 500);
            Capteur capteur3 = new Capteur(3, "capteur de puissance", "puissance", "p", 50);
            Capteur capteur4 = new Capteur(4, "capteur de lumière", "luminiosité", "l", 100);
            capteur1.Mesurer(25.5);
            capteur2.Mesurer(220);
            capteur3.Mesurer(15);

            capteur1.Afficher();
            Console.WriteLine("Actif= " + capteur1.EstActif());


            capteur2.Afficher();
            Console.WriteLine("Actif= " + capteur2.EstActif());

            capteur3.Afficher();
            Console.WriteLine("Actif= " + capteur3.EstActif());

            //temperature
            capteur1.setValeurMesuree(-30);
            Console.WriteLine(capteur1.Afficher());

            //tension valide
            capteur2.setValeurMesuree(5);
            Console.WriteLine(capteur2.Afficher());

            //tension valide
            capteur2.setValeurMesuree(-5);
            Console.WriteLine(capteur2.Afficher());

            List<Capteur> capteurs = new List<Capteur>();
            capteurs.Add(capteur1);
            capteurs.Add(capteur2);
            capteurs.Add(capteur3);
            capteurs.Add(capteur4);

            capteurs.Remove(capteur2);
            capteurs.Remove(capteur4);
            Console.WriteLine("\ncapteurs apres suppression de capteur 2 et 4:\n");
            foreach (Capteur capteur in capteurs)
            {
                Console.WriteLine(capteur.Afficher());
                Console.WriteLine(capteur.DepasseSeuil() ? "Dépasse le seuil" : "Ne depasse pas le seuil");
                capteur.reset();
                Console.WriteLine(capteur.Afficher());
            }


        }
    }
}
