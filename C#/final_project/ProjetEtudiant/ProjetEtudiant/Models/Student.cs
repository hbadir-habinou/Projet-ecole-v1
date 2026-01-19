using System;

namespace ProjetEtudiant.Models
{
    internal class Student
    {
        // Propriétés avec l'attribut "required" pour s'assurer qu'elles sont initialisées
        public required string Matricule { get; set; }
        public required string Nom { get; set; }
        public required string Prenom { get; set; }
        public string? Email { get; set; }
        public required string Niveau { get; set; }
        public string? NomParent { get; set; }
        public string? EmailParent { get; set; }
        public required string Statut { get; set; }
        public decimal RestePension { get; set; }
        public DateTime DateInscription { get; set; }

        // Constructeur pour initialiser les propriétés de l'objet
        public Student(string matricule, string nom, string prenom, string email, string niveau,
                       string nomParent, string emailParent, string statut, decimal restePension, DateTime dateInscription)
        {
            Matricule = matricule;
            Nom = nom;
            Prenom = prenom;
            Email = email;
            Niveau = niveau;
            NomParent = nomParent;
            EmailParent = emailParent;
            Statut = statut;
            RestePension = restePension;
            DateInscription = dateInscription;
        }

        // Constructeur sans paramètres si nécessaire (en cas de création d'un objet sans initialisation immédiate)
        public Student() { }
    }
}
