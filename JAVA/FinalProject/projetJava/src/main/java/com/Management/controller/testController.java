package com.Management.controller;

import org.springframework.stereotype.Controller;
import org.springframework.web.bind.annotation.*;

@Controller

public class testController {
	@GetMapping("/")
	public String RedirigerClient() {
		return "client/login";
	}
	 @GetMapping("/admin")
     public String showAdminDashboard() {
        return "admin/home"; // Chemin dans le dossier templates/admin/dashboard.html
       }  
	 @GetMapping("/stock")
	    public String stockPage() {
	        // Retourne la page stock située dans templates/site_principal/stock.html
	        return "admin/site_principal/stock";
	    }
	    @GetMapping("/listeFR")
	    public String liste() {
	        // Retourne la page stock située dans templates/site_principal/stock.html
	        return "admin/site_principal/liste";
	    }

}
