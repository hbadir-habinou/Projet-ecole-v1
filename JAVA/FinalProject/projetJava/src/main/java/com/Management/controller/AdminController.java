package com.Management.controller;
import org.springframework.stereotype.Controller;
import org.springframework.ui.Model;
import org.springframework.web.bind.annotation.PostMapping;

@Controller
public class AdminController {

    @PostMapping("/admin/login")
    public String handleLogin(String email, String password, Model model) {
        // Vérification des identifiants
        if ("admin@gmail.com".equals(email) && "admin".equals(password)) {
            // Redirection vers stock.html si les identifiants sont corrects
            return "redirect:/stock";
        }

        // Si les identifiants sont incorrects, retourner à la page de connexion avec un message d'erreur
        model.addAttribute("error", "Adresse e-mail ou mot de passe incorrect.");
        return "admin/home"; // Nom du fichier HTML de connexion dans templates/
    }
}


