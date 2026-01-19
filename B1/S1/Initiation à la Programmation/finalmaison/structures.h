#ifndef STRUCTURES_H_INCLUDED
#define STRUCTURES_H_INCLUDED
struct Etudiant {
                char nom[30];
                char sexe;
                int solvabilite;
                int matricule;
                char datenaissance[20];
                };
 struct Classe{  char niveau[03];
                 char specialite[15];
                 char anneeScolaire[15];
               };

#endif // STRUCTURES_H_INCLUDED
