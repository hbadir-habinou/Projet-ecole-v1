package devoir26;
import java.util.Arrays;
import java.util.Random;
import java.util.Scanner;
import java.util.*;
public class devoir {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);
        while (true) {
            System.out.println("Entrez le numéro de l'exercice (1-26) ou 0 pour quitter :");
            int choix = scanner.nextInt();
            if (choix == 0) break;
            switch (choix) {
                case 1 -> exercice1();
                case 2 -> exercice2();
                case 3 -> exercice3();
                case 4 -> exercice4();
                case 5 -> exercice5();
                case 6 -> exercice6();
                case 7 -> exercice7();
                case 8 -> exercice8();
                case 9 -> exercice9();
                case 10 -> exercice10();
                case 11 -> exercice11();
                case 12 -> exercice12();
                case 13 -> exercice13();
                case 14 -> exercice14();
                case 15 -> exercice15();
                case 16 -> exercice16();
                case 17 -> exercice17();
                case 18 -> exercice18();
                case 19 -> exercice19();
                case 20 -> exercice20();
                case 21 -> exercice21();
                case 22 -> exercice22();
                case 23 -> exercice23();
                case 24 -> exercice24();
                case 25 -> exercice25();
                case 26 -> exercice26();
                default -> System.out.println("Choix invalide.");
            }
        }
        scanner.close();
    }

    static void exercice1() {
        System.out.println("Hello, World!");
    }

    static void exercice2() {
        Scanner scanner = new Scanner(System.in);
        System.out.println("Entrez un nombre : ");
        int nombre = scanner.nextInt();
        System.out.println(nombre % 2 == 0 ? "Pair" : "Impair");
    }

    static void exercice3() {
        Scanner scanner = new Scanner(System.in);
        System.out.println("Entrez un nombre : ");
        int nombre = scanner.nextInt();
        for (int i = 1; i <= 10; i++) {
            System.out.println(nombre + " x " + i + " = " + (nombre * i));
        }
    }

    static void exercice4() {
        Scanner scanner = new Scanner(System.in);
        System.out.println("Entrez un nombre : ");
        int nombre = scanner.nextInt();
        int fact = 1;
        for (int i = 2; i <= nombre; i++) fact *= i;
        System.out.println("Factorielle : " + fact);
    }

    static void exercice5() {
        Scanner scanner = new Scanner(System.in);
        System.out.println("Entrez un nombre : ");
        int n = scanner.nextInt();
        int somme = n * (n + 1) / 2;
        System.out.println("Somme : " + somme);
    }

    static void exercice6() {
        Scanner scanner = new Scanner(System.in);
        System.out.println("Température en Celsius : ");
        double celsius = scanner.nextDouble();
        double fahrenheit = celsius * 9 / 5 + 32;
        System.out.println("En Fahrenheit : " + fahrenheit);
    }

    static void exercice7() {
        Scanner scanner = new Scanner(System.in);
        System.out.println("Entrez votre âge : ");
        int age = scanner.nextInt();
        System.out.println(age >= 18 ? "Majeur" : "Mineur");
    }

    static void exercice8() {
        Scanner scanner = new Scanner(System.in);
        System.out.println("Entrez deux nombres : ");
        int a = scanner.nextInt();
        int b = scanner.nextInt();
        System.out.println("Le plus grand est : " + Math.max(a, b));
    }

    static void exercice9() {
        Scanner scanner = new Scanner(System.in);
        System.out.println("Entrez une note : ");
        int note = scanner.nextInt();
        if (note >= 90) System.out.println("Excellent");
        else if (note >= 75) System.out.println("Bien");
        else if (note >= 50) System.out.println("Suffisant");
        else System.out.println("Insuffisant");
    }

    static void exercice10() {
        Scanner scanner = new Scanner(System.in);
        System.out.println("Entrez un nombre (1-7) : ");
        int jour = scanner.nextInt();
        String[] jours = {"Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi", "Samedi", "Dimanche"};
        if (jour >= 1 && jour <= 7) System.out.println(jours[jour - 1]);
        else System.out.println("Jour invalide");
    }

    static void exercice11() {
        Scanner scanner = new Scanner(System.in);
        String mdp = "1234";
        System.out.println("Entrez le mot de passe : ");
        String entree = scanner.next();
        System.out.println(entree.equals(mdp) ? "Accès accordé" : "Accès refusé");
    }

    static void exercice12() {
        Scanner scanner = new Scanner(System.in);
        System.out.println("Entrez les trois côtés : ");
        int a = scanner.nextInt();
        int b = scanner.nextInt();
        int c = scanner.nextInt();
        if (a + b > c && a + c > b && b + c > a) System.out.println("Triangle valide");
        else System.out.println("Triangle invalide");
    }

    static void exercice13() {
        Scanner scanner = new Scanner(System.in);
        System.out.println("Montant de l'achat : ");
        double montant = scanner.nextDouble();
        if (montant > 100) montant *= 0.9;
        System.out.println("Montant final : " + montant);
    }

    static void exercice14() {
        Scanner scanner = new Scanner(System.in);
        System.out.println("Entrez deux nombres et l'opération (+, -, *, /) : ");
        double a = scanner.nextDouble();
        double b = scanner.nextDouble();
        String op = scanner.next();
        switch (op) {
            case "+" -> System.out.println("Résultat : " + (a + b));
            case "-" -> System.out.println("Résultat : " + (a - b));
            case "*" -> System.out.println("Résultat : " + (a * b));
            case "/" -> System.out.println("Résultat : " + (b != 0 ? a / b : "Division par zéro impossible"));
            default -> System.out.println("Opération invalide");
        }
    }

       static void exercice15() {
        int[] tableau = {1, 2, 3, 4, 5};
        for (int val : tableau) {
            System.out.println(val);
        }
    }

    static void exercice16() {
        Scanner scanner = new Scanner(System.in);
        int[] tableau = new int[5];
        int somme = 0;
        System.out.println("Entrez 5 nombres :");
        for (int i = 0; i < 5; i++) {
            tableau[i] = scanner.nextInt();
            somme += tableau[i];
        }
        System.out.println("Somme : " + somme);
    }

    static void exercice17() {
        Scanner scanner = new Scanner(System.in);
        int[] tableau = {1, 2, 3, 4, 5};
        System.out.println("Entrez un nombre : ");
        int nombre = scanner.nextInt();
        boolean trouve = false;
        for (int val : tableau) {
            if (val == nombre) {
                trouve = true;
                break;
            }
        }
        System.out.println(trouve ? "Nombre trouvé" : "Nombre non trouvé");
    }

    static void exercice18() {
        Scanner scanner = new Scanner(System.in);
        int[] tableau = new int[5];
        System.out.println("Entrez 5 nombres :");
        for (int i = 0; i < 5; i++) tableau[i] = scanner.nextInt();
        Arrays.sort(tableau);
        System.out.println("Tableau trié : " + Arrays.toString(tableau));
    }

    static void exercice19() {
        int[] tableau = {1, 2, 3, 4, 5};
        System.out.println("Tableau original : " + Arrays.toString(tableau));
        for (int i = 0; i < tableau.length / 2; i++) {
            int temp = tableau[i];
            tableau[i] = tableau[tableau.length - 1 - i];
            tableau[tableau.length - 1 - i] = temp;
        }
        System.out.println("Tableau inversé : " + Arrays.toString(tableau));
    }

    static void exercice20() {
        Scanner scanner = new Scanner(System.in);
        int[] notes = new int[5];
        int somme = 0;
        System.out.println("Entrez 5 notes :");
        for (int i = 0; i < 5; i++) {
            notes[i] = scanner.nextInt();
            somme += notes[i];
        }
        double moyenne = (double) somme / notes.length;
        System.out.println("Moyenne : " + moyenne);
    }

    static void exercice21() {
        int[] tableau = new int[10];
        Random random = new Random();
        int[] frequence = new int[11];
        for (int i = 0; i < 10; i++) {
            tableau[i] = random.nextInt(10) + 1;
            frequence[tableau[i]]++;
        }
        System.out.println("Tableau : " + Arrays.toString(tableau));
        for (int i = 1; i <= 10; i++) {
            if (frequence[i] > 0) {
                System.out.println(i + " apparaît " + frequence[i] + " fois");
            }
        }
    }

    static void exercice22() {
        Scanner scanner = new Scanner(System.in);
        int somme = 0, count = 0;
        System.out.println("Entrez les notes (-1 pour terminer) :");
        while (true) {
            int note = scanner.nextInt();
            if (note == -1) break;
            somme += note;
            count++;
        }
        if (count > 0) {
            int moyenne = somme / count;
            if (moyenne >= 90) System.out.println("Excellent");
            else if (moyenne >= 75) System.out.println("Bien");
            else if (moyenne >= 50) System.out.println("Suffisant");
            else System.out.println("Insuffisant");
        } else {
            System.out.println("Aucune note saisie");
        }
    }

    static void exercice23() {
        Scanner scanner = new Scanner(System.in);
        double solde = 0;
        while (true) {
            System.out.println("1: Déposer | 2: Retirer | 3: Afficher solde | 0: Quitter");
            int choix = scanner.nextInt();
            if (choix == 0) break;
            if (choix == 1) {
                System.out.println("Montant à déposer : ");
                solde += scanner.nextDouble();
            } else if (choix == 2) {
                System.out.println("Montant à retirer : ");
                double montant = scanner.nextDouble();
                if (montant <= solde) solde -= montant;
                else System.out.println("Solde insuffisant");
            } else if (choix == 3) {
                System.out.println("Solde : " + solde);
            }
        }
    }

    static void exercice24() {
        Scanner scanner = new Scanner(System.in);
        System.out.println("Entrez un nombre : ");
        int nombre = scanner.nextInt();
        System.out.println("Entrez l'intervalle (début et fin) : ");
        int debut = scanner.nextInt();
        int fin = scanner.nextInt();
        for (int i = debut; i <= fin; i++) {
            System.out.println(nombre + " x " + i + " = " + (nombre * i));
        }
    }

    static void exercice25() {
        Scanner scanner = new Scanner(System.in);
        System.out.println("Entrez un nombre : ");
        int nombre = scanner.nextInt();
        boolean estPremier = nombre > 1;
        for (int i = 2; i <= Math.sqrt(nombre); i++) {
            if (nombre % i == 0) {
                estPremier = false;
                break;
            }
        }
        System.out.println(estPremier ? "Nombre premier" : "Pas un nombre premier");
    }

    static void exercice26() {
        Scanner scanner = new Scanner(System.in);
        System.out.println("Entrez le jour et le mois de naissance (JJ MM) : ");
        int jour = scanner.nextInt();
        int mois = scanner.nextInt();
        String signe = switch (mois) {
            case 1 -> (jour <= 20 ? "Capricorne" : "Verseau");
            case 2 -> (jour <= 18 ? "Verseau" : "Poissons");
            case 3 -> (jour <= 20 ? "Poissons" : "Bélier");
            case 4 -> (jour <= 20 ? "Bélier" : "Taureau");
            case 5 -> (jour <= 20 ? "Taureau" : "Gémeaux");
            case 6 -> (jour <= 21 ? "Gémeaux" : "Cancer");
            case 7 -> (jour <= 22 ? "Cancer" : "Lion");
            case 8 -> (jour <= 22 ? "Lion" : "Vierge");
            case 9 -> (jour <= 22 ? "Vierge" : "Balance");
            case 10 -> (jour <= 22 ? "Balance" : "Scorpion");
            case 11 -> (jour <= 21 ? "Scorpion" : "Sagittaire");
            case 12 -> (jour <= 21 ? "Sagittaire" : "Capricorne");
            default -> "Date invalide";
        };
        System.out.println("Signe astrologique : " + signe);
    }
}
