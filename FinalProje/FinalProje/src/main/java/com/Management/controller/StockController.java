package com.Management.controller;

import org.springframework.stereotype.Controller;
import org.springframework.web.bind.annotation.*;

@Controller
public class StockController {

    @GetMapping("/stock")
    public String stockPage() {
        // Retourne la page stock située dans templates/site_principal/stock.html
        return "site_principal/stock";
    }
    @GetMapping("/listeFR")
    public String liste() {
        // Retourne la page stock située dans templates/site_principal/stock.html
        return "site_principal/liste";
    }
}
