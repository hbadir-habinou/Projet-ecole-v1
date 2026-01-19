import java.util.Scanner;

public class somme {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);

        System.out.print("Entrez le nombre : ");
        int nombre1 = scanner.nextDouble();
        int resultat =nombre1%2;


        System.out.println("La somme des deux nombres est : " + somme);

        scanner.close();
    }
}
**************************************
package com.keyce.bank;
import java.util.Scanner;
public class somme {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);

        System.out.print("Entrez le nombre : ");
        int nombre1 = (int) scanner.nextDouble();
        int resultat =nombre1%2;
        
        if (resultat==0) {
            System.out.println("Le Nombre " + nombre1+" est pair");

            
        } else {System.out.println("Le Nombre " + nombre1+" est impair");}

        

        scanner.close();
    }
}