package com.keyce.bank;

public class Compte {
	private static int compteur;
	private String numeroCompte;
	private String proprietaire;
	private long solde;
	private String typedecompte; //compte courat ou d epargne
	public String getNumeroCompte() {
		return numeroCompte;         }
	public void setNumeroCompte(String numeroCompte) {
		this.numeroCompte=numeroCompte;         }
	public String setProprietaire(String proprietaire) {
		return proprietaire;
	}
	public long getSolde(long solde) {
		return solde;
	}
	public void setTypeDeCompte(String typeDeCompte ) {
		this.typedecompte=typeDeCompte;
	}
    public Compte() {
    	solde=0;
    	proprietaire="";
    	typedecompte="courant";
    }
    public Compte(String proprietaire) {
    	this.proprietaire=proprietaire;
    	compteur++;
    	
    }
    public Compte(String proprietaire, long solde) {
    	this.proprietaire=proprietaire;
    	this.solde=solde;
    	typedecompte="COURANT";
    	System.out.println("COMPTE "+this.proprietaire+ " crée");//
    	compteur++;
    }
    public void consulter() {
    	System.out.println("\n");
    	System.out.println (">>>>>>>ETAT DU COMPTE BANCAIRE<<<<<<<");
    	System.out.println ("Propriétaire: "+proprietaire);
    	System.out.println ("Type De Compte :"+typedecompte);
    	System.out.print (" Solde :" +solde);
    	System.out.println ("\n-------------------------------");
    	
    	
    	
    }
    public void debiter(long montant) {
    	 solde=solde-montant;	
    	System.err.println ("\n---------------DETTE----------------");
         System.err.println("Compte de M "+proprietaire+" debite de "+montant);
         System.err.println("Nouveau solde "+solde);
    }
  public void crediter(long montant) {
	  solde=solde+montant;
	  System.err.println ("\n---------------AJOUT----------------");
	  System.err.println("Compte de M "+proprietaire+" credite de "+montant);
      System.err.println("Nouveau solde "+solde);
    }
  public static void tableauBord() {
	   System.out.println("\n*********TABLEAU DE BORD**********");
	   System.out.println("Le Nombre de Comptes est  " + compteur );
	   
  }
}
