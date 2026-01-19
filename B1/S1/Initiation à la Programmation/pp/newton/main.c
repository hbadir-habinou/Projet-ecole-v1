#include <stdio.h>
#include <stdlib.h>

int main(void) {
  // Initialisation des variables
  char noms[20][20];
  int groupes[20][2];

  // Saisie des noms des étudiants
  for (int i = 0; i < 20; i++) {
    printf("Nom de l'étudiant %d : ", i + 1);
    scanf("%s", noms[i]);
  }

  // Mélange des noms
  for (int i = 0; i < 20; i++) {
    int j = rand() % 20;
    char temp[20];
    strcpy(temp, noms[i]);
    strcpy(noms[i], noms[j]);
    strcpy(noms[j], temp);
  }

  // Création des groupes
  for (int i = 0; i < 20; i++) {
    groupes[i][0] = i;
    groupes[i][1] = i + 1;
  }

  // Mélange des groupes
  for (int i = 0; i < 20; i++) {
    int j = rand() % 20;
    int temp[2];
    temp[0] = groupes[i][0];
    temp[1] = groupes[i][1];
    groupes[i][0] = groupes[j][0];
    groupes[i][1] = groupes[j][1];
    groupes[j][0] = temp[0];
    groupes[j][1] = temp[1];
  }

  // Affichage des groupes
  for (int i = 0; i < 20; i++) {
    printf("Groupe %d : %s, %s\n", i + 1, noms[groupes[i][0]], noms[groupes[i][1]]);
  }

  return 0;
}
