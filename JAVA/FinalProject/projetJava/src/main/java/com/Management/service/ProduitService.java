package com.Management.service;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import com.Management.entity.EntityProduit;
import com.Management.repository.ProduitRepository;

@Service
public class ProduitService {

    @Autowired
    private ProduitRepository produitRepository;

    public void ajouterProduit(EntityProduit produit) {
        produitRepository.save(produit);
    }
}