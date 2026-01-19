#ifndef DATA_PROCESSING_H_INCLUDED
#define DATA_PROCESSING_H_INCLUDED
#ifndef DATA_PROCESSING_H
#define DATA_PROCESSING_H

#include <stdio.h>
#include <stdlib.h>
#include <string.h>

// Demander à l'utilisateur d'entrer les données d'un étudiant
struct Etudiant get_user_input();

// Gérer la liste des étudiants
int manage_student_list(struct Etudiant **etudiants, int *n);

// Écrire les données dans un fichier CSV
int write_data_to_csv_file(const char *filename, const struct Etudiant *etudiants, int n);

// Trier les données des étudiants par ordre alphabétique
void sort_students(struct Etudiant *etudiants, int n);

#endif // DATA_PROCESSING_H_INCLUDED
