using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TF_2025_ArchiLogi_RappelOO.Interfaces;

namespace TF_2025_ArchiLogi_RappelOO.Models
{
    // : => Héritage et implémentation
    // tous ce qui est en public / protected depuis animal
    // sont accessible dans pegase
    public class Pegase : Animal, IAnimalMythologique
    {
        // Source et legend sont apportés par l'implémentation
        // de IAnimalMythlogique
        public string Source { get; set; } = "Grecque";

        public string Legend()
        {
            return "Pégase est un cheval ailé de la mythologie grecque, fils de Poséidon et de la Gorgone Méduse, né du sang de cette dernière lorsque Persée lui trancha la tête.";
        }


        public void Vol()
        {
            Console.WriteLine("Notre pegase vol");
        }

        // override => une définition en virtual ou une méthode abstract
        // on peut override une méthode qui a été override
        public override string ToString()
        {
            return "C'est un Pegase";
        }

        public override void Manger()
        {
            Console.WriteLine("Je mange du foin");
        }
    }
}
