package com.Management.repository;

import org.springframework.data.jpa.repository.JpaRepository;
import com.Management.entity.EntityProduit;

public interface ProduitRepository extends JpaRepository<EntityProduit, Long> {
}