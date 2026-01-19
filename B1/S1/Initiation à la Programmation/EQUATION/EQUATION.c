#include <stdio.h>
#include <stdlib.h>
#include <math.h>

int main() {
  // Déclaration des variables
  float a,b,c;
   float x1,x2,discriminant;
   float reel,imaginaire;

  // Boucle de validation des coefficients
  do { printf("Entrez les coefficients a,b et c (a est non-nul): \n");
    printf("Entrez la valeur de a : \n");
    scanf("%f",&a);
    printf("Entrez la valeur de b : \n");
    scanf("%f",&b);
  } while (a == 0 );

  // Demande de la valeur de c
  printf("Entrez la valeur de c : \n");
  scanf("%f",&c);

 // Affichage de l'équation
  if (a == 1) {
        printf("L equation est X^2 ");
    } else {
        printf("L equation est %fX^2 ", a);
    }
      if (b >= 0) {
        printf("+ ");

    } else {
        printf("- ");
    }
     if (b == 1) {
        printf("x ",fabs(b)); }
        else if (b == -1) {
        printf("x ",fabs(b)); }
         else {
    printf("%fx ", fabs(b));}

    if (c >= 0) {
        printf("+ ");
    } else {
        printf("- ");
    }
printf("%f = 0\n", fabs(c));
// Calcul du discriminant
  discriminant=b*b - 4*(a*c);
  printf("Le discriminant est:%f\n",discriminant);

  // Résolution de l'équation
  if (discriminant > 0) {
    x1 = (-b - sqrt(discriminant)) / (2 * a);
    x2 = (-b + sqrt(discriminant)) / (2 * a);
    printf("Les solutions de l equation sont : x1 = %f et x2 = %f\n", x1, x2);
  } else if (discriminant == 0) {
    x1 = x2 = -b / (2 * a);
    printf("La solution double de l equation est : x0 = %f\n", x1);
  } else {
    reel= -b/ (2*a);
    imaginaire= sqrt(-discriminant) / (2 * a);
    printf("La premiere solution est x1 = %f - %fi \n",reel,imaginaire);
    printf("La seconde solution de l equation est x2 = %f + %fi \n",reel,imaginaire);

  }

  return 0;
}
