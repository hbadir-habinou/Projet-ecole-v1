#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "structure.h"
#include "files_utils.h"
#include "data_processing.h"

int main() {
    Classe classe = enterClassDetails();
    char fileName[50];
    sprintf(fileName, "%s_%s_%s.csv", classe.niveau, classe.specialite, classe.anneeScolaire);

    if (checkIfFileExists(fileName)) {
        // Charger les données des étudiants existants dans la classe à partir du fichier CSV
        // ...

    } else {
        createCSVFile(&classe);
    }

    int capacity = 10; // Taille initiale du tableau d'étudiants
    int totalEtudiants = 0;
    Etudiant *etudiants = malloc(capacity * sizeof(Etudiant));

    int recommencer = 1;
    while (recommencer) {
        Etudiant etudiant = enterStudentDetails();
        if (totalEtudiants == capacity) {
            capacity *= 2;
            etudiants = realloc(etudiants, capacity * sizeof(Etudiant));
        }
        etudiants[totalEtudiants++] = etudiant;

        printf("Souhaitez-vous ajouter un autre étudiant ? (1 pour oui, 0 pour non): ");
        scanf("%d", &recommencer);
    }

    addStudentToFile(fileName, etudiants, &totalEtudiants);

    free(etudiants);
    return 0;
}
