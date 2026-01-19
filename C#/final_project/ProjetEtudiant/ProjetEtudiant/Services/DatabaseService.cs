using Microsoft.Data.SqlClient;
using MySqlConnector;
using ProjetEtudiant.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjetEtudiant.Services
{
    internal class DatabaseService
    {
        // Chaîne de connexion à la base de données MySQL en local
        private readonly string connectionString = "Server=127.0.0.1;Database=student_management;User ID=root;Password=;";

        // Méthode pour obtenir une connexion à la base de données
        private MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        // Méthode asynchrone pour ajouter un étudiant à la base de données
        public async Task AddStudentAsync(Student student)
        {
            using (var connection = GetConnection())
            {
                await connection.OpenAsync();
                string query = "INSERT INTO students (Matricule, Nom, Prenom, Email, Niveau, NomParent, EmailParent, Statut, RestePension, DateInscription) " +
                               "VALUES (@Matricule, @Nom, @Prenom, @Email, @Niveau, @NomParent, @EmailParent, @Statut, @RestePension, @DateInscription)";

                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Matricule", student.Matricule);
                    cmd.Parameters.AddWithValue("@Nom", student.Nom);
                    cmd.Parameters.AddWithValue("@Prenom", student.Prenom);
                    cmd.Parameters.AddWithValue("@Email", student.Email);
                    cmd.Parameters.AddWithValue("@Niveau", student.Niveau);
                    cmd.Parameters.AddWithValue("@NomParent", student.NomParent);
                    cmd.Parameters.AddWithValue("@EmailParent", student.EmailParent);
                    cmd.Parameters.AddWithValue("@Statut", student.Statut);
                    cmd.Parameters.AddWithValue("@RestePension", student.RestePension);
                    cmd.Parameters.AddWithValue("@DateInscription", student.DateInscription);

                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        // Méthode asynchrone pour obtenir tous les étudiants
        public async Task<List<Student>> GetStudentsAsync()
        {
            List<Student> students = new List<Student>();

            using (var connection = GetConnection())
            {
                await connection.OpenAsync();
                string query = "SELECT * FROM students";

                using (var cmd = new MySqlCommand(query, connection))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var student = new Student
                        {
                            Matricule = reader.GetString("Matricule"),
                            Nom = reader.GetString("Nom"),
                            Prenom = reader.GetString("Prenom"),
                            Email = reader.GetString("Email"),
                            Niveau = reader.GetString("Niveau"),
                            NomParent = reader.GetString("NomParent"),
                            EmailParent = reader.GetString("EmailParent"),
                            Statut = reader.GetString("Statut"),
                            RestePension = reader.GetDecimal("RestePension"),
                            DateInscription = reader.GetDateTime("DateInscription")
                        };
                        students.Add(student);
                    }
                }
            }

            return students;
        }

        // Méthode asynchrone pour ajouter un paiement
        public async Task AddPaymentAsync(Payment payment)
        {
            using (var connection = GetConnection())
            {
                await connection.OpenAsync();
                string query = "INSERT INTO payments (NumeroVersement, Matricule, AmountPaid, RemainingBalance, DatePayment) " +
                               "VALUES (@NumeroVersement, @Matricule, @AmountPaid, @RemainingBalance, @DatePayment)";

                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@NumeroVersement", payment.BillNumber);
                    cmd.Parameters.AddWithValue("@Matricule", payment.StudentId);
                    cmd.Parameters.AddWithValue("@AmountPaid", payment.AmountPaid);
                    cmd.Parameters.AddWithValue("@RemainingBalance", payment.AmountRest);
                    cmd.Parameters.AddWithValue("@DatePayment", payment.PaymentDate);

                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        // Méthode asynchrone pour obtenir tous les paiements
        public async Task<List<Payment>> GetPaymentsAsync()
        {
            List<Payment> payments = new List<Payment>();

            using (var connection = GetConnection())
            {
                await connection.OpenAsync();
                string query = "SELECT * FROM payments";

                using (var cmd = new MySqlCommand(query, connection))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var payment = new Payment
                        {
                            BillNumber = reader.GetString("NumeroVersement"),
                            StudentId = reader.GetString("Matricule"),
                            AmountPaid = reader.GetDecimal("AmountPaid"),
                            AmountRest = reader.GetDecimal("RemainingBalance"),
                            PaymentDate = reader.GetDateTime("DatePayment")
                        };
                        payments.Add(payment);
                    }
                }
            }

            return payments;
        }
    }
}
