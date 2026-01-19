package com.b2a;
import java.util.Scanner;

public class MonPremierProgramme {

	public static void main(String[] args) {
		
		/*Scanner scanner = new Scanner(System.in);
        System.out.print("Entrez la marque de la voiture : ");
        String a = scanner.nextLine();
        System.out.print("Entrez la couleur de la voiture : ");
        String b = scanner.nextLine();
		System.out.println("Enfin sur Eclipse il a fallu du temps");
		System.out.println();*/
		Voiture v=new Voiture();
		v.marque("yoyobar");
		System.out.println();
		Voiture v1=new Voiture("Yamar","blanche");
		System.out.println();
		v.rouler(15);
		v.rouler(15);
		v.rouler(15);
		System.out.println();
		int victimes = v.cogner();
		
		
		/*double a;
		double b;
		
		//Faire L' addition de deux nombres
		Scanner scanner = new Scanner(System.in);
        System.out.print("Entrez la valeur de a : ");
         a = scanner.nextDouble();
        System.out.print("Entrez la valeur de b : ");
         b = scanner.nextDouble();
        double somme = a + b;
        System.out.println("La somme de "+a+" + "+b+" = " + somme);
        
        
        //Faire le soustraction
        Scanner scanner1 = new Scanner(System.in);
        System.out.print("Entrez la valeur de a : ");
         a = scanner1.nextDouble();
        System.out.print("Entrez la valeur de b : ");
         b = scanner1.nextDouble();
        double dif = a - b;
        System.out.println("La somme de "+a+" - "+b+" = " + dif);

        scanner.close();
        */
	}

}
