
using TF_2025_ArchiLogi_RappelOO.Interfaces;
using TF_2025_ArchiLogi_RappelOO.Models;

// Impossible avec une classe abstraite
// Animal animal = new Animal();

// Impossible avec une interface
// IAnimalMythologique iAnimal = new IAnimalMythologique();

Pegase pegase = new Pegase();
Console.WriteLine(pegase);

//Polymorphisme
Animal animalPegase = pegase;
IAnimalMythologique iAnimalPegase = pegase;

// Pas présent dans animal 
// animalPegase.Vol();

// le cast va être oligatoire pour accéder à Vol()
if (animalPegase is Pegase)
{
    Pegase p = (Pegase)animalPegase;
    p.Vol();
}

// autre façon de vérifier la forme de l'enfant
switch (animalPegase)
{
    case Pegase p:
        p.Vol();
        break;
}