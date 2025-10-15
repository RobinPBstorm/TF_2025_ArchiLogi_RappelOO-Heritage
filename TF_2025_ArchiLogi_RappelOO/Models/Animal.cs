using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TF_2025_ArchiLogi_RappelOO.Models
{
    // abstract => pas instanciation de cette classe
    // => pas de new
    public abstract class Animal
    {
        public string Nom { get; set; }
        public int NombrePatte { get; set; }


        // une classe abstraite peut avoir des méthode abstraite

        public void Cri()
        {
            Console.WriteLine("Le cri de notre animal");
        }

        // Méthode abstraite
        // abstract => nous oblige a réécrire ce comportement
        // dans les classes dérivées
        public abstract void Manger();


        // override => Réécrit le corps de la méthode venant du parent
        // Ici le parent, c'est object
        public override string ToString()
        {
            // base.ToString => Fait appel à la précédemment
            // définition de la méthode
            return base.ToString();
        }
    }
}
