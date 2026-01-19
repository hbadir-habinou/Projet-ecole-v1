#include <gtk/gtk.h>

int main(int argc, char *argv[]) {
  // Créer un nouveau widget de fenêtre
  GtkWidget *window = gtk_window_new(GTK_WINDOW_TOPLEVEL);

  // Définir le titre de la fenêtre
  gtk_window_set_title(window, "Calculatrice");

  // Créer un nouveau widget de label
  GtkWidget *label_premier_nombre = gtk_label_new("Premier nombre :");

  // Créer un nouveau widget d'entrée de texte
  GtkWidget *entry_premier_nombre = gtk_entry_new();

  // Créer un nouveau widget de label
  GtkWidget *label_deuxieme_nombre = gtk_label_new("Deuxième nombre :");

  // Créer un nouveau widget d'entrée de texte
  GtkWidget *entry_deuxieme_nombre = gtk_entry_new();

  // Créer un nouveau widget de bouton
  GtkWidget *button_multiplier = gtk_button_new_with_label("Multiplier");

  // Connecter l'événement "clicked" du bouton à la fonction de traitement
  g_signal_connect(button_multiplier, "clicked", G_CALLBACK(multiplier), NULL);

  // Ajouter les widgets à la fenêtre
  gtk_container_add(GTK_CONTAINER(window), label_premier_nombre);
  gtk_container_add(GTK_CONTAINER(window), entry_premier_nombre);
  gtk_container_add(GTK_CONTAINER(window), label_deuxieme_nombre);
  gtk_container_add(GTK_CONTAINER(window), entry_deuxieme_nombre);
  gtk_container_add(GTK_CONTAINER(window), button_multiplier);

  // Afficher la fenêtre
  gtk_widget_show_all(window);

  // Lancer la boucle de réception des événements
  gtk_main();

  return 0;
}

void multiplier(GtkWidget *widget, gpointer data) {
  // Obtenir les valeurs des champs de texte
  int premier_nombre = atoi(gtk_entry_get_text(GTK_ENTRY(entry_premier_nombre)));
  int deuxieme_nombre = atoi(gtk_entry_get_text(GTK_ENTRY(entry_deuxieme_nombre)));

  // Calculer le résultat
  int resultat = premier_nombre * deuxieme_nombre;

  // Afficher le résultat
  gtk_label_set_text(GTK_LABEL(label_resultat), gtk_string_new(g_strdup_printf("%d", resultat)));
}
