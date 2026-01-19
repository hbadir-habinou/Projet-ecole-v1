package com.Management.controller;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Controller;
import org.springframework.ui.Model;
import org.springframework.web.bind.annotation.*;
import com.Management.entity.EntityProduit;
import com.Management.service.ProduitService;

import src.main.java.com.bookStore.controller.Book;
import src.main.java.com.bookStore.controller.MyBookList;
import src.main.java.com.bookStore.controller.PathVariable;
import src.main.java.com.bookStore.controller.RequestMapping;

@Controller
@RequestMapping("/admin")
public class ProduitController {

    @Autowired
    private ProduitService produitService;

    @GetMapping("/stock")
    public String afficherPageStock(Model model) {
        model.addAttribute("produit", new EntityProduit());
        return "admin/stock";
    }

    @PostMapping("/ajouter-produit")
    public String ajouterProduit(@ModelAttribute("produit") EntityProduit produit, Model model) {
        produitService.ajouterProduit(produit);
        model.addAttribute("message", "Produit ajouté avec succès !");
        return "redirect:/admin/stock";
    }
    @RequestMapping("/mylist/{id}")
	public String getMyList(@PathVariable("id") int id) {
		Book b=service.getBookById(id);
		MyBookList mb=new MyBookList(b.getId(),b.getName(),b.getAuthor(),b.getPrice());
		myBookService.saveMyBooks(mb);
		return "redirect:/my_books";
	}
	
}
