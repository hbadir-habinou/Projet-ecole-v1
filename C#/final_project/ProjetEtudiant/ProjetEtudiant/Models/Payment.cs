using System;

namespace ProjetEtudiant.Models
{
    internal class Payment
    {
        // Propriétés avec l'attribut "required" pour s'assurer qu'elles sont initialisées
        public required string BillNumber { get; set; }
        public required string StudentId { get; set; }
        public required string Nom { get; set; }
        public required string Prenom { get; set; }
        public required decimal AmountPaid { get; set; }
        public required decimal AmountRest { get; set; }
        public required DateTime PaymentDate { get; set; }

        // Constructeur pour initialiser les propriétés de l'objet Payment
        public Payment(string billNumber, string studentId, string nom, string prenom,
                       decimal amountPaid, decimal amountRest, DateTime paymentDate)
        {
            BillNumber = billNumber;
            StudentId = studentId;
            Nom = nom;
            Prenom = prenom;
            AmountPaid = amountPaid;
            AmountRest = amountRest;
            PaymentDate = paymentDate;
        }

        // Constructeur sans paramètres si nécessaire
        public Payment() { }
    }
}
