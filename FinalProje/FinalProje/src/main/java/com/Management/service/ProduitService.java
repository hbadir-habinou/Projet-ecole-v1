package com.Management.service;
import com.Management.entity.EntityProduit;
import com.Management.repository.ProduitRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

@Service
public class ProduitService {

    @Autowired
    private ProduitRepository produitRepository;

    public EntityProduit ajouterProduit(EntityProduit produit) {
        return produitRepository.save(produit);  // Ajoute le produit dans la base de données
    }
}