#ifndef STRUCTURE_H_INCLUDED
#define STRUCTURE_H_INCLUDED
#ifndef STRUCTURES_H
#define STRUCTURES_H

#define MAX_NOM 50
#define MAX_MATRICULE 7
#define MAX_DATE_NAISSANCE 10
#define MAX_NIVEAU 2
#define MAX_SPECIALITE 10
#define MAX_ANNEE_SCOLAIRE 10

typedef struct {
    int numero;
    char nom[50];
    char matricule[];
    char sexe;
    char dateNaissance[MAX_DATE_NAISSANCE];
    int solvable; // Utilisons un entier pour représenter un booléen
} Etudiant;

typedef struct {
    char niveau[MAX_NIVEAU];
    char specialite[MAX_SPECIALITE];
    char anneeScolaire[MAX_ANNEE_SCOLAIRE];
} Classe;

#endif /* STRUCTURES_H */


#endif // STRUCTURE_H_INCLUDED
