package com.Management.entity;

import jakarta.persistence.*;

@Entity
@Table(name = "produit") // Correspond à la table "produit" dans la base de données
public class EntityProduit {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY) // Auto-incrément pour l'id
    private Long id;

    @Column(name = "nom", nullable = false)
    private String nom;

    @Column(name = "prix", nullable = false)
    private Double prix;

    @Column(name = "description", nullable = true)
    private String description;

    // Constructeur par défaut
    public EntityProduit() {}

    // Getters et Setters
    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getNom() {
        return nom;
    }

    public void setNom(String nom) {
        this.nom = nom;
    }

    public Double getPrix() {
        return prix;
    }

    public void setPrix(Double prix) {
        this.prix = prix;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    // Méthode toString (facultatif mais utile pour le debug)
    @Override
    public String toString() {
        return "EntityProduit [id=" + id + ", nom=" + nom + ", prix=" + prix + ", description=" + description + "]";
    }
}
