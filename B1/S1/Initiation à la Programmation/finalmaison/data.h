#ifndef DATA_H_INCLUDED
#define DATA_H_INCLUDED
void InfosClasse(struct Classe classe1){
                   printf("Donner le niveau de la classe\n");
                   scanf("%c",&classe1.niveau);
                   printf("Donner la specialite de la classe\n");
                   scanf("%c",&classe1.specialite);
                   printf("Donner l annee scolaire de la classe\n");
                   scanf("%c",&classe1.anneeScolaire);}
void InfosEtudiant(struct Etudiant etudiant1){
                   printf("Donner le nom de l eleve\n");
                   scanf("%c",&etudiant1.nom);
                   printf("Donner le matricule de l eleve\n");
                   scanf("%d",&etudiant1.matricule);
                   printf("Donner la date de naissance de l eleve\n");
                   scanf("%c",&etudiant1.datenaissance);
                   printf("Donner la situation de solvabilte de l eleve (1)pour valide et (0) pour non valide\n");
                   scanf("%d",&etudiant1.solvabilite);
                }
#endif // DATA_H_INCLUDED
