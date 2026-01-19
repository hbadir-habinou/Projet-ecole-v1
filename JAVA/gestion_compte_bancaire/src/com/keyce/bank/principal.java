package com.keyce.bank;

public class principal {
	
	public static void main(String[] args) {
		Compte compte1= new Compte("YASSER",100000);
		Compte compte2= new Compte("ARAFAT",15000);
		//compte1.consulter();
		compte1.setTypeDeCompte("EPARGNE");
		System.out.println("\n\n..............................");
		//compte1.consulter();
		//compte2.consulter();
		
		//compte1.debiter(40000);
		compte1.consulter();
		compte2.consulter();
		Compte.tableauBord();
		
	}

}
