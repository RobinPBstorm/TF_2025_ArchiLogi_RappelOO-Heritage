using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TF_2025_ArchiLogi_RappelOO.Interfaces
{
    public interface IAnimalMythologique
    {
        // Ici, on définit les méthodes et les propriétés
        // qui devront être présente dans toute nos implémentations
        string Source { get; set; }

        // On définit que les prototypes des méthodes
        // => pas de corps de méthode ici
        string Legend();
    }
}
