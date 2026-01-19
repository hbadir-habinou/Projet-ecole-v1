#include<stdio.h>
#include<stdlib.h>
#include<math.h>
#include<stdbool.h>
int main(){ bool verif;
	      float a,b;
	      srand(time(NULL));
	      int nbre= rand()%12;
                 printf("Pensez a un nombre Entier\n");
	       switch (nbre){
	    case 0: printf("Ajouter 05 a ce nombre\n");
	            printf("Multiplier le resultat obtenu par 04\n");
	            printf("Retirer 10 a ce resultat\n");
	            printf("Entrer la valeur finale de l operation\n");
	            scanf("%f",&b);
	            a=(b-10)/4;
	            printf("La valeur du debut est %f\n",a);

	    break ;
	    case 1: printf("Elever le nombre au carre\n");
	            printf("Ajouter 10 au resultat\n");
	            printf("Multiplier le resultat par 02\n");
	            printf("Entrer la valeur finale de l operation\n");
	            scanf("%f",&b);
	            a=sqrt((b/2)-10);
	            printf("La valeur du debut est %f\n",a);

	    break ;
	    case 2: printf("Multiplier ce nombre par 03\n");
	            printf("Retirer 05 a ce resultat\n");
	            printf("Ajouter 15 au resultat de l operation precedente\n");
	            printf("Entrer la valeur finale de l operation\n");
	            scanf("%f",&b);
	            a=(b-10)/3;
	            printf("La valeur du debut est %f\n",a);

	    break ;
	    case 3: printf("Ajouter 10 a ce nombre\n");
	            printf("Multiplier le resultat obtenu par 02\n");
	            printf("Retirer 05 a ce resultat\n");
	            printf("Ajouter 15 a ce nombre\n");
	            printf("Entrer la valeur finale de l operation\n");
	            scanf("%f",&b);
	            a=(b-30)/2;
	            printf("La valeur du debut est %f\n",a);

	    break ;
	    case 4: printf("Elever ce nombre au carre\n");
	            printf("Ajouter 05 a ce resultat\n");
	            printf("Retirer 10 a ce resultat\n");
	            printf("Multiplier le tout par 02\n");
	            printf("Entrer la valeur finale de l operation\n");
	            scanf("%f",&b);
	            a=sqrt((b+10)/2);
	            printf("La valeur du debut est %f\n",a);

	    break ;
	    case 5: printf("Retirer 02 a ce nombre\n");
	            printf("Ajouter 10 a ce resultat\n");
	            printf("Multiplier par 04 le resultat obtenu\n");
	            scanf("%f",&b);
	            a=(b-32)/4;
	            printf("La valeur du debut est %f\n",a);

	    break ;
	    case 6:printf("Multiplier ce nombre par 10\n");
	            printf("Retirer 20 au resultat\n");
	            printf("Ajouter 06 au resultat obtenu\n");
	            printf("Entrer la valeur finale de l operation\n");
	            scanf("%f",&b);
	            a=(b+14)/10;
	            printf("La valeur du debut est %f\n",a);
	    break ;
	    case 7: printf("Multiplier  ce nombre par 3\n");
	            printf("Soustraire 02 au resultat obtenu \n");
	            printf("Ajouter 05 a ce resultat\n");
	            printf("Diviser le tout par 02\n");
	            printf("Entrer la valeur finale de l operation\n");
	            scanf("%f",&b);
	            a=(2*b-3)/3;
	            printf("La valeur du debut est %f\n",a);
	     break ;

	            case 8: printf("Diviser ce nombre par 02\n");
	            printf("Multiplier le resultat par 03 \n");
	            printf("Ajouter 06 a ce resultat\n");
	            printf("Soustraire 02 au resultat\n");
	            printf("Entrer la valeur finale de l operation\n");
	            scanf("%f",&b);
	            a=(2*b-8)/3;
	            printf("La valeur du debut est %f\n",a);
	     break ;
	             case 9: printf("Multiplier  ce nombre par 4\n");
	            printf("Ajouter 20 au resultat obtenu \n");
	            printf("Diviser le tout par 02 \n");
	            printf("Soustraire 10 au resultat final\n");
	            printf("Entrer la valeur finale de l operation\n");
	            scanf("%f",&b);
	            a=(2*b)/4;
	            printf("La valeur du debut est %f\n",a);
	     break ;
	              case 10: printf("Diviser ce nombre par 02\n");
	            printf("Additionner 04 au resultat obtenu \n");
	            printf("Soustraire 05 a ce resultat\n");
	            printf("Multiplier  le tout par 02\n");
	            printf("Entrer la valeur finale de l operation\n");
	            scanf("%f",&b);
	            a=b+2;
	            printf("La valeur du debut est %f\n",a);
	     break ;
	              case 11: printf("Ajouter  22 ce nombre\n");
	            printf("Soustraire 02 au resultat obtenu \n");
	            printf("Diviser le tout par 02\n");
	            printf("Multiplier par 05\n");
	            printf("Entrer la valeur finale de l operation\n");
	            scanf("%f",&b);
	            a=(2*b-100)/5;
	            printf("La valeur du debut est %f\n",a);
	     break ;
                   }
	             printf("Ai je trouve la valeur du debut si oui reponder par true si non par false\n");
	             scanf("%u",&verif);
	             if(verif=true) { printf("Youpii j ai reussi a lire dans ton esprit\n");}
	              else {printf("Oh desole\n");}
	             return 0;}
