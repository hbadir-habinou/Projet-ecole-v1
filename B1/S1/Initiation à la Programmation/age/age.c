#include<stdio.h>
#include<stdlib.h>
#include<stdbool.h>
int main() {
  // Déclaration des variables
  char nom[50];
  int age;
  char sexe;
  bool continuer=true;

  // Boucle principale
  while (continuer==true) {
    // Saisie des données
    printf("Quel est votre nom  ");
    scanf("%s", nom);
    printf("Quel est votre age ? ");
    scanf("%d", &age);
    printf("Quel est votre sexe M ou F ? ");
    scanf(" %c", &sexe);

    // Traitement des données
    if (sexe == 'F') {
      if (age <= 21) {
        printf("Bonjour Mademoiselle %s !\n", nom);
      } else {
        printf("Bonjour Madame %s !\n", nom);
      }
    } else {
      printf("Bonjour Monsieur %s !\n", nom);
    }

    // Demande de confirmation
    printf("Voulez vous etre salue a nouveau  true ou false  ");
    scanf(" %d", &continuer);
  }

  return 0;
}

