<?php
$multiple_dir = 'multiple';

// Détecter le système d'exploitation et définir le chemin du bureau
if (strtoupper(substr(PHP_OS, 0, 3)) === 'WIN') {
    $desktop_dir = getenv('USERPROFILE') . '\Desktop\compressed_files';
} else {
    $desktop_dir = getenv('HOME') . '/Desktop/compressed_files';
}

if (is_dir($multiple_dir)) {
    $files = glob($multiple_dir . '/*');

    // Vérifier si le dossier de destination existe, sinon le créer
    if (!is_dir($desktop_dir)) {
        if (!mkdir($desktop_dir, 0777, true)) {
            echo "<script>alert('Impossible de créer le dossier sur le bureau. Vérifiez les permissions.'); window.location.href='results.php';</script>";
            exit;
        }
    }

    // Copier les fichiers compressés dans le dossier sur le bureau
    foreach ($files as $file) {
        if (!copy($file, $desktop_dir . '/' . basename($file))) {
            echo "<script>alert('Erreur lors de la copie du fichier : " . basename($file) . "'); window.location.href='results.php';</script>";
            exit;
        }
    }

    // Afficher un message de confirmation
    echo "<script>alert('Les fichiers ont été téléchargés avec succès sur votre bureau.'); window.location.href='results.php';</script>";
    exit;
} else {
    echo "Aucun fichier à télécharger.";
}
?>
