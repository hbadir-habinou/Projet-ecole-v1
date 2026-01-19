#include <stdio.h>
#include <stdlib.h>

int main()
{   char nom[255];
    int numero,action;
    char email[255];
    FILE *file;
     printf("Quelle action souhaitez-vous effectuer ?\n\n");
  printf("1. Ajouter un utilisateur\n");
  printf("2. Modifier un utilisateur\n");
  printf("3. Supprimer un utilisateur\n");
  scanf("%d", &action);
  switch (action) {

  case 1:
    /* Ajouter un utilisateur */
    printf("Veuillez saisir le nom de l'utilisateur : ");
    scanf("%s", nom);

    printf("Veuillez saisir le numero de téléphone de l'utilisateur : ");

    scanf("%d", numero);

    printf("Veuillez saisir l'adresse mail de l'utilisateur : ");
    scanf("%s", email);
    file=fopen("utilisateurs.csv","a");
    if (file==NULL) {
            printf("ECHEC\n");
            return 1;
    }
    fprintf (file,"%s;%d;%s\n",nom,numero,email);
    fclose(file);
 }   return 0;
}
