#include <stdio.h>
#include <stdlib.h>
#include "STRUCTURE.h"
#include "file_utils.h"
#include "data_processing.h"

int main() {
  // Demander les détails de la classe
  struct Classe classe;
  printf("Niveau : ");
  scanf("%s", classe.niveau);
  printf("Spécialité : ");
  scanf("%s", classe.specialite);
  printf("Année scolaire : ");
  scanf("%s", classe.anneeScolaire);

  // Vérifier si le fichier CSV existe déjà
  char filename[50];
  sprintf(filename, "%s.csv", classe.niveau);
  struct Etudiant *etudiants = NULL;
  int n = 0;
  if (read_data_from_csv_file(filename, &etudiants, &n) == 0) {
    // Le fichier CSV existe déjà, charger les données existantes
    printf("Fichier CSV trouvé.\n");
  } else {
    // Le fichier CSV n'existe pas, créer un nouveau fichier
    printf("Fichier CSV non trouvé.\n");
    n = 0;
  }

  // Ajouter des étudiants
  while (1) {
    // Demander à l'utilisateur si l'on souhaite ajouter un autre étudiant
    printf("Voulez-vous ajouter un autre étudiant ? (o/n) ");
    char reponse;
    scanf(" %c", &reponse);
    if (reponse == 'n') {
      break;
    }

    // Ajouter un étudiant
    étudiants = realloc(etudiants, (n + 1) * sizeof(struct Etudiant));
    étudiants[n] = get_user_input();
    n++;
  }

  // Trier les données des étudiants par ordre alphabétique
  sort_students(etudiants, n);

  // Écrire les données des étudiants dans le fichier CSV
  write_data_to_csv_file(filename, etudiants, n);


