package com.Management.controller;

import org.springframework.stereotype.Controller;
import org.springframework.web.bind.annotation.*;

@Controller

public class testController {
	@GetMapping("/")
	public String home() {
		return "home";
	}
	@GetMapping("/inscription_admin")
    public String showInscriptionPage() {
        return "inscription_admin"; // Correspond à inscription_admin.html dans le dossier templates
    }

}
