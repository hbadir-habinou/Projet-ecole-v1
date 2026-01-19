#ifndef SUM_H_INCLUDED
#define SUM_H_INCLUDED
int additionner(int a, int b){
              printf("Please enter the first number \n");
              scanf("%d",&a);
              printf("Please enter the second number \n");
              scanf("%d",&b);
                int somme=a+b;
               printf("The sum is %d\n",somme);
                return somme;}
int soustraction(int a, int b){
               printf("Please enter the first number \n");
              scanf("%d",&a);
              printf("Please enter the second number \n");
              scanf("%d",&b);
               int diff=a-b;
               printf("The difference is %d\n",diff);
                return diff;}

#endif // SUM_H_INCLUDED
