<?php
if (isset($_GET['file'])) {
    $file = 'multiple/' . $_GET['file'];
    if (file_exists($file)) {
        unlink($file);
        header('Location: results.php');
        exit;
    } else {
        echo "Fichier non trouvé.";
    }
} else {
    echo "Aucun fichier spécifié.";
}
?>
