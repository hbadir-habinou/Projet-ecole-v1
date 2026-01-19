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

@Controller
public class ProduitController {

    @Autowired
    private ProduitService produitService;

    @GetMapping("/ajouter-produit")
    public String afficherFormulaireAjout(Model model) {
        return "site_principal/stock";  // Retourner le nom du fichier HTML
    }

    @PostMapping("/ajouter-produit")
    public String ajouterProduit(@RequestParam("nom") String nom, 
                                 @RequestParam("prix") Double prix, 
                                 @RequestParam("description") String description, 
                                 Model model) {
        EntityProduit produit = new EntityProduit();
        produit.setNom(nom);
        produit.setPrix(prix);
        produit.setDescription(description);
        
        produitService.ajouterProduit(produit);

        model.addAttribute("message", "Produit ajouté avec succès !");
        return "site_principal/stock";  // Afficher à nouveau le formulaire après l'ajout
    }
    @Autowired
    private ProduitRepository produitRepository;

    @GetMapping("/liste")
    public String afficherListe(Model model) {
        model.addAttribute("produits", produitRepository.findAll());
        return "site_principal/liste"; // Nom de la vue
    }
    
    
    
    
    
}