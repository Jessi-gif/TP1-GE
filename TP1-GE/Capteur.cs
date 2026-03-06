using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace TP1_GE
{
    internal class Capteur
    {
        private int Id;
        private string Nom;
        private string Type;
        private double ValeurMesuree;
        private string Unite;
        private double Seuil;
        public Capteur(int id, string nom, string type, string unite,double seuil)
        {
            Id = id;
            Nom = nom;
            Type = type;
            ValeurMesuree = 0;
            Unite = unite;
            Seuil = seuil;
        }
        public Capteur()
        {
            Id = 0;
            Nom = "";
            Type = "";
            ValeurMesuree = 0;
            Unite = "";
            Seuil = 0;
        }
      
        public void Mesurer(double valeur)
        {
            ValeurMesuree = valeur;
        }
        public string Afficher()
        {
        
            return "capteur "+Id +"-"+Nom+": "+Type+", "+ValeurMesuree ;
        }
        public  bool EstActif()
        {
            if (ValeurMesuree == 0)
            {
                return false;
            }
            else return true;
        }
        public int getId()
        {
            return Id;
        }
        public string getNom()
        {
            return Nom;
        }
public string getType()
        {
            return Type;
        }
        public double getValeurMesuree()
        {
            return ValeurMesuree;
        }
        public string getUnite()
        {
            return Unite;
        }
        public void setNom(string n)
        {
            Nom = n;
        }
        public void setValeurMesuree( double v)
        {
            if (Type == "tension" || Type == "courant" && v < 0)
            {
                Console.WriteLine("affectation d'une valeur negative interdite. Affectation de 0 a été faite");
                ValeurMesuree = 0;
            }
            else
            ValeurMesuree = v;
                
        }
public void setUnite(string u)
        {
            Unite = u;
        }
        public void reset() { ValeurMesuree = 0; }
        public bool DepasseSeuil()
        {
            if (ValeurMesuree >= Seuil)
            {
                return true;
            }
            else return false;
        }
    }
}