package com.b2a;

public class Voiture {

	public String marque;
	private int Kilometrage = 0;
	private String couleur;
	
	public void Klaxonner() {
		

	}
	
	public Voiture() {
		marque="MERCEDES";
		couleur="Rouge";
		Kilometrage=0;
		System.out.println("La voiture de marque "+marque+" de couleur "+couleur+" et de kilometrage "+Kilometrage+" vient d'etre cree");
	}
	
	public String marque(String marque){
		this.marque=marque;
		return marque;
	}
	//surcharger
	
	public Voiture(String marque, String couleur) {
		this.marque = marque;
		this.couleur = couleur;
		System.out.println("La voiture de marque "+marque+" de couleur "+couleur+" vient d'etre cree");
		
	}
	
	public void rouler(int nbr) {   //Definir comment mes voitures routes
		//Kilometrage=Kilometrage+nbr;
		Kilometrage+=nbr;
		System.out.println("Le nouveau kilometrage est "+Kilometrage);

	}
	
	/*
	 * Definir comment ma voiture cogne fort. A la fin, 
	 * elle retourne le nombre de personnes
	 */
	
	public int cogner() { 
		return 0;
	}
}

