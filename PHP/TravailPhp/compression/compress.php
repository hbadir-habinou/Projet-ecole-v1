<?php
// Fonction pour la compression Huffman (à compléter selon l'exemple précédent)
function compressFile($fileContent) {
    // Utilisation de l'algorithme de Huffman
    $frequencies = getFrequency($fileContent);
    $huffmanTree = buildHuffmanTree($frequencies);
    $huffmanCodes = getHuffmanCodes($huffmanTree);

    // Compression : remplace chaque caractère par son code binaire
    $compressedData = '';
    foreach (str_split($fileContent) as $char) {
        $compressedData .= $huffmanCodes[$char];
    }

    // Sauvegarder le fichier compressé dans un fichier .keyce
    $filePath = 'compressed_file.keyce'; // Le nom du fichier compressé
    file_put_contents($filePath, $compressedData);  // Enregistre la donnée compressée

    return $filePath; // Retourne le chemin du fichier compressé
}

// Si un fichier a été téléchargé
if ($_FILES['file']['error'] == UPLOAD_ERR_OK) {
    // Lire le contenu du fichier
    $fileContent = file_get_contents($_FILES['file']['tmp_name']);
    
    // Appeler la fonction de compression
    $compressedFilePath = compressFile($fileContent);
    
    // Déclencher le téléchargement du fichier compressé
    header('Content-Type: application/octet-stream');
    header('Content-Disposition: attachment; filename="' . basename($compressedFilePath) . '"');
    header('Content-Length: ' . filesize($compressedFilePath));

    // Lire et envoyer le fichier au navigateur pour le téléchargement
    readfile($compressedFilePath);

    // Supprimer le fichier après l'avoir envoyé
    unlink($compressedFilePath);
    exit;
} else {
    echo "Erreur dans l'upload du fichier.";
}
?>
