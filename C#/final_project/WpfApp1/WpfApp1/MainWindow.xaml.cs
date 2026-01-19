using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public class MainWindow : Window
    {
        public MainWindow()
        {
            Title = "Interface Automatique";
            Width = 400;
            Height = 300;

            // Créer une grille pour organiser les éléments
            Grid grid = new Grid();
            this.Content = grid;

            // Ajouter des lignes et colonnes à la grille
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition());
            grid.RowDefinitions.Add(new RowDefinition());

            grid.ColumnDefinitions.Add(new ColumnDefinition());
            grid.ColumnDefinitions.Add(new ColumnDefinition());

            // Création du TextBox
            TextBox textBox = new TextBox
            {
                Margin = new Thickness(10),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetRow(textBox, 0);
            Grid.SetColumnSpan(textBox, 2);
            grid.Children.Add(textBox);

            // Création du Label
            Label label = new Label
            {
                Content = "Nom:",
                Margin = new Thickness(10),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetRow(label, 1);
            Grid.SetColumn(label, 0);
            grid.Children.Add(label);

            // Création du Button
            Button button = new Button
            {
                Content = "Valider",
                Margin = new Thickness(10),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            button.Click += Button_Click;
            Grid.SetRow(button, 2);
            Grid.SetColumn(button, 1);
            grid.Children.Add(button);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Bouton cliqué !");
        }
    }
}
