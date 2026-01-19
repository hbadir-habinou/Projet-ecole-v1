#ifndef STRUCTURE_H_INCLUDED
#define STRUCTURE_H_INCLUDED
#include <stdio.h>
#include <stdbool.h>
// Structure Etudiant
struct Etudiant {
  int numero;
  char nom[50];
  char matricule[7];
  char sexe;
  char dateNaissance[10];
  bool solvable;
};

// Structure Classe
struct Classe {
  char niveau[2];
  char specialite[20];
  char anneeScolaire[10];
};
#endif // STRUCTURE_H_INCLUDED
