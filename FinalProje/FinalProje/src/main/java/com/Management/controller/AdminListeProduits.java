package com.Management.controller;
import com.Management.entity.EntityProduit;
import com.Management.service.ProduitService;

import java.util.List;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Controller;
import org.springframework.ui.Model;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestParam;
import com.Management.repository.ProduitRepository;

public class AdminListeProduits {
	
	@Autowired
    private ProduitRepository produitRepository;

    @GetMapping("/liste")
    public String afficherListe(Model model) {
        List<EntityProduit> produits = produitRepository.findAll(); // Récupérer tous les produits
        model.addAttribute("produits", produits); // Ajouter les produits au modèle
        return "site_principal/liste"; // Retourner le nom du template Thymeleaf
    }
    

}
