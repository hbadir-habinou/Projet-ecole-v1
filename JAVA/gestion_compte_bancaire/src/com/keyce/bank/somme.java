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
        
        System.out.print("Entrez votre age : ");
        int age = (int) scanner.nextDouble();
        if (age>=21) {
        	System.out.println("Vous etes Majeur");

        	
        } else if(age<19 && age>12) {System.out.println("Vous etes adolescent");}
         
        else  {System.out.println("Vous etes mineur");}
        scanner.close();
    }
}