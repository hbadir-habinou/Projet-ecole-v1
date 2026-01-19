package com.b2a;
import java.util.Random;
import java.util.Scanner;


public class penser {

	public static void main(String[] args) {
		 int Pense;
	        int x;
	        Random rand = new Random();
	        int op1 = rand.nextInt(10) + 2;
	        int op2 = rand.nextInt(10) + 2;
	        int op3 = rand.nextInt(10) + 2;

	        int operation = op1;
	        operation *= op2;
	        operation -= op3;
	        Scanner scanner = new Scanner(System.in);
	        System.out.println("Veuillez penser à un nombre");
	        System.out.println("Veuillez ajouter " + op1 + " à votre nombre");
	        System.out.println("Veuillez multiplier par " + op2 + " le résultat précédent");
	        System.out.println("Veuillez soustraire " + op3 + " au résultat précédent");
	        System.out.print("Veuillez entrer le résultat obtenu : ");
	        x = scanner.nextInt();

	        Pense = ((x + op3)/op2)-op1;

	        System.out.println("Le nombre que vous avez pensé est : " + Pense);


	}

}
