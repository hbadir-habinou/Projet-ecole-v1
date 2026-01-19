<?php

function huffmanDecompress($encodedData, $codes) {
    $reverseCodes = array_flip($codes);
    $decodedData = '';
    $currentCode = '';

    $length = strlen($encodedData);
    for ($i = 0; $i < $length; $i++) {
        $currentCode .= $encodedData[$i];
        if (isset($reverseCodes[$currentCode])) {
            $decodedData .= $reverseCodes[$currentCode];
            $currentCode = '';
        }
    }

    return $decodedData;
}

if ($_SERVER['REQUEST_METHOD'] == 'POST' && isset($_FILES['file'])) {
    $file = $_FILES['file'];
    $file_tmp_name = $file['tmp_name'];
    $file_name = $file['name'];
    $file_size = $file['size'];
    $file_type = $file['type'];

    // Vérifier si le fichier a été uploadé avec succès
    if ($file['error'] !== UPLOAD_ERR_OK) {
        switch ($file['error']) {
            case UPLOAD_ERR_INI_SIZE:
                echo "Le fichier dépasse la taille maximale autorisée par le serveur.";
                break;
            case UPLOAD_ERR_FORM_SIZE:
                echo "Le fichier dépasse la taille maximale autorisée par le formulaire.";
                break;
            case UPLOAD_ERR_PARTIAL:
                echo "Le fichier n'a été que partiellement uploadé.";
                break;
            case UPLOAD_ERR_NO_FILE:
                echo "Aucun fichier n'a été uploadé.";
                break;
            case UPLOAD_ERR_NO_TMP_DIR:
                echo "Le dossier temporaire est manquant.";
                break;
            case UPLOAD_ERR_CANT_WRITE:
                echo "Échec de l'écriture du fichier sur le disque.";
                break;
            case UPLOAD_ERR_EXTENSION:
                echo "Une extension PHP a arrêté l'upload du fichier.";
                break;
            default:
                echo "Erreur inconnue lors de l'upload du fichier.";
                break;
        }
        exit;
    }

    // Lire le contenu du fichier compressé
    $compressed_content = file_get_contents($file_tmp_name);
    if ($compressed_content === false) {
        echo "Erreur lors de la lecture du fichier compressé.";
        exit;
    }

    // Désérialiser le contenu du fichier compressé
    $compressed_data = @unserialize($compressed_content);
    if ($compressed_data === false) {
        echo "Erreur lors de la désérialisation du fichier compressé.";
        exit;
    }

    // Extraire les métadonnées
    $metadata = $compressed_data['metadata'];
    $original_name = $metadata['original_name'];
    $original_size = $metadata['original_size'];
    $original_type = $metadata['original_type'];

    // Décompresser les données
    $decodedData = huffmanDecompress($compressed_data['data'], $compressed_data['codes']);

    // Sauvegarder le fichier décompressé
    $decompressed_file_name = $original_name;
    file_put_contents($decompressed_file_name, $decodedData);

    // Envoyer le fichier décompressé à l'utilisateur
    header('Content-Description: File Transfer');
    header('Content-Type: ' . $original_type);
    header('Content-Disposition: attachment; filename="' . basename($decompressed_file_name) . '"');
    header('Expires: 0');
    header('Cache-Control: must-revalidate');
    header('Pragma: public');
    header('Content-Length: ' . filesize($decompressed_file_name));
    readfile($decompressed_file_name);

    // Supprimer le fichier temporaire
    unlink($decompressed_file_name);
    exit;
} else {
    echo "Erreur lors de l'upload du fichier.";
}
?>
