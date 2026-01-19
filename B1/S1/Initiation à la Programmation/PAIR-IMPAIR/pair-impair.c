#include <stdio.h>
#include <stdlib.h>

int main()
{ int nbre;
   printf ("ENTRER UN NOMBRE\n");
      scanf("%d",&nbre);
      if (nbre%2==0){
           printf ("nombre %d est pair \n", nbre);
      } else {
           printf ("nombre %d est impair \n", nbre);
      }


    return 0;
}
