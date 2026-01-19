package test;

//Rectangle.java
public class Rectangle {
 private double largeur;
 private double hauteur;

 // Constructeur
 public Rectangle(double largeur, double hauteur) {
     this.largeur = largeur;
     this.hauteur = hauteur;
 }

 // Accesseurs (getters)
 public double getLargeur() {
     return largeur;
 }

 public double getHauteur() {
     return hauteur;
 }

 // Mutateurs (setters)
 public void setLargeur(double largeur) {
     this.largeur = largeur;
 }

 public void setHauteur(double hauteur) {
     this.hauteur = hauteur;
 }

 // Méthode pour calculer l'aire
 public double calculerAire() {
     return largeur * hauteur;
 }

 // Méthode pour calculer le périmètre
 public double calculerPerimetre() {
     return 2 * (largeur + hauteur);
 }

 // Méthode statique pour créer un rectangle avec des dimensions spécifiques
 public static Rectangle creerRectangle(double largeur, double hauteur) {
     return new Rectangle(largeur, hauteur);
 }
}