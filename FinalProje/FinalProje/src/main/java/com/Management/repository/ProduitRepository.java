package com.Management.repository;

import com.Management.entity.EntityProduit;
import org.springframework.data.jpa.repository.JpaRepository;

public interface ProduitRepository extends JpaRepository<EntityProduit, Long> {
    // Pas besoin d'ajouter une méthode si vous ne voulez pas personnaliser la recherche.
}


