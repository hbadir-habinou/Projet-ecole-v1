#include<stdio.h>
#include <gtk/gtk.h>

typedef struct {
    char nom[50];
    char poste[50];
    int age;
} Employe;

// Fonction pour ajouter un employé
void ajouter_employe(GtkWidget *widget, Employe *employe) {
    // Ici, vous implémenterez le code pour ajouter un nouvel employé à votre système
    // Par exemple, vous pourriez utiliser une boîte de dialogue pour saisir les détails de l'employé
    // et ensuite ajouter ces détails à votre base de données ou à une structure de données en mémoire
}

// Fonction pour modifier un employé
void modifier_employe(GtkWidget *widget, Employe *employe) {
    // Ici, vous implémenterez le code pour modifier les détails d'un employé existant
    // Vous pourriez afficher une liste d'employés existants et permettre à l'utilisateur de sélectionner un employé à modifier
    // Ensuite, vous pouvez afficher une boîte de dialogue pré-remplie avec les détails de l'employé sélectionné et permettre à l'utilisateur de les modifier
}

// Fonction pour supprimer un employé
void supprimer_employe(GtkWidget *widget, Employe *employe) {
    // Ici, vous implémenterez le code pour supprimer un employé de votre système
    // Vous pourriez afficher une liste d'employés existants et permettre à l'utilisateur de sélectionner un employé à supprimer
    // Ensuite, vous confirmez la suppression avec une boîte de dialogue


int main(int argc, char *argv[]) {
    gtk_init(&argc, &argv);

    // ... (Création de la fenêtre principale, des boutons, etc.)

    // Création des boutons pour les opérations
    GtkWidget *ajouter_button = gtk_button_new_with_label("Ajouter employé");
    g_signal_connect(ajouter_button, "clicked", G_CALLBACK(ajouter_employe), NULL);

    GtkWidget *modifier_button = gtk_button_new_with_label("Modifier employé");
    g_signal_connect(modifier_button, "clicked", G_CALLBACK(modifier_employe), NULL);

    GtkWidget *supprimer_button = gtk_button_new_with_label("Supprimer employé");
    g_signal_connect(supprimer_button, "clicked", G_CALLBACK(supprimer_employe), NULL);

    // ... (Ajout des boutons à la fenêtre, affichage de la fenêtre principale, lancement de la boucle principale GTK)

    return 0;
}
