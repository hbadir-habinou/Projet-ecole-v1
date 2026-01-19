#ifndef FILE_UTILS_H_INCLUDED
#define FILE_UTILS_H_INCLUDED
#include <stdio.h>
#include <stdlib.h>
#include <stdio.h>

// Fonction pour lire les données d'un fichier CSV
int read_data_from_csv_file(const char *filename, struct Etudiant **etudiants, int *n) {
  // Ouvrir le fichier en mode lecture
  FILE *fp = fopen(filename, "r");
  if (fp == NULL) {
    return -1;
  }

  // Lire les données du fichier
  int i = 0;
  while (!feof(fp)) {
    struct Etudiant etudiant;
    fscanf(fp, "%d,%s,%s,%s,%s\n", &etudiant.numero, etudiant.nom, etudiant.matricule, etudiant.sexe, etudiant.dateNaissance);
    etudiants = realloc(etudiants, (i + 1) * sizeof(struct Etudiant));
    etudiantss[i] = etudiant;
    i++;
  }

  // Fermer le fichier
  fclose(fp);

  // Retourner le nombre d'étudiants
  *n = i;
  return 0;
}

// Fonction pour écrire les données d'un tableau d'étudiants dans un fichier CSV
int write_data_to_csv_file(const char *filename, const struct Etudiant *etudiants, int n) {
  // Ouvrir le fichier en mode écriture
  FILE *fp = fopen(filename, "w");
  if (fp == NULL) {
    return -1;
  }

  // Écrire les données du tableau dans le fichier
  for (int i = 0; i < n; i++) {
    fprintf(fp, "%d,%s,%s,%s,%s\n", étudiants[i].numero, étudiants[i].nom, étudiants[i].matricule, étudiants[i].sexe, étudiants[i].dateNaissance);
  }

  // Fermer le fichier
  fclose(fp);

  return 0;
}

#endif // FILE_UTILS_H_INCLUDED
