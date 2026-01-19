<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Huffman Decompression</title>
</head>
<body>
    <h1>Huffman File Decompression</h1>
    <form action="" method="post" enctype="multipart/form-data">
        <label for="file">Select compressed file to decompress:</label>
        <input type="file" name="file" id="file" required>
        <button type="submit">Decompress</button>
    </form>

    <?php
    if ($_SERVER['REQUEST_METHOD'] == 'POST' && isset($_FILES['file'])) {
        $file = $_FILES['file'];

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
        $compressed_data = file_get_contents($file['tmp_name']);
        $compressed_data = unserialize($compressed_data);

        // Décompresser les fichiers
        $decompressed_files = decompressFiles($compressed_data);

        // Sauvegarder les fichiers décompressés
        foreach ($decompressed_files as $decompressed_file) {
            file_put_contents('decompressed_' . $decompressed_file['name'], $decompressed_file['data']);
        }

        echo "Les fichiers ont été décompressés avec succès.";
    }

    // Fonctions PHP pour la décompression de Huffman
    function buildHuffmanTreeFromCodes($codes) {
        $root = new HuffmanNode(null, 0);
        foreach ($codes as $byte => $code) {
            $current = &$root;
            foreach (str_split($code) as $bit) {
                if ($bit == '0') {
                    if (!$current->left) {
                        $current->left = new HuffmanNode(null, 0);
                    }
                    $current = $current->left;
                } else {
                    if (!$current->right) {
                        $current->right = new HuffmanNode(null, 0);
                    }
                    $current = $current->right;
                }
            }
            $current->byte = $byte;
        }
        return $root;
    }

    function decodeData($encodedData, $huffmanTree) {
        $current = $huffmanTree;
        $decodedData = '';
        foreach (str_split($encodedData) as $bit) {
            $current = $bit == '0' ? $current->left : $current->right;
            if ($current->byte !== null) {
                $decodedData .= $current->byte;
                $current = $huffmanTree;
            }
        }
        return $decodedData;
    }

    function decompressFiles($compressed_data) {
        $decompressed_files = [];
        $codes = $compressed_data['codes'];
        $huffmanTree = buildHuffmanTreeFromCodes($codes);

        foreach ($compressed_data['files'] as $file) {
            $decodedData = decodeData($file['data'], $huffmanTree);
            $decompressed_files[] = [
                'name' => $file['name'],
                'data' => $decodedData
            ];
        }

        return $decompressed_files;
    }

    class HuffmanNode {
        public $byte;
        public $freq;
        public $left = null;
        public $right = null;

        public function __construct($byte, $freq) {
            $this->byte = $byte;
            $this->freq = $freq;
        }
    }
    ?>
</body>
</html>
