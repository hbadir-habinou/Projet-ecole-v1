<?php
$multiple_dir = 'multiple';
if (is_dir($multiple_dir)) {
    $files = glob($multiple_dir . '/*');
    foreach ($files as $file) {
        unlink($file);
    }
    header('Location: results.php');
    exit;
} else {
    echo "Aucun fichier à supprimer.";
}
?>
