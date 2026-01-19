<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Huffman Compression</title>
</head>
<body>
    <h1>Huffman File Compression</h1>
    <form action="" method="post" enctype="multipart/form-data">
        <label for="files">Select files to compress:</label>
        <input type="file" name="files[]" id="files" multiple required>
        <button type="submit">Compress and Download</button>
    </form>

    <?php
    if ($_SERVER['REQUEST_METHOD'] == 'POST' && isset($_FILES['files'])) {
        $files = $_FILES['files'];

        // Vérifier si les fichiers ont été uploadés avec succès
        foreach ($files['error'] as $error) {
            if ($error !== UPLOAD_ERR_OK) {
                switch ($error) {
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
        }

        // Compresser les fichiers
        $compressed_data = compressFiles($files);

        // Sauvegarder les fichiers compressés avec les métadonnées
        $compressed_file_name = 'compressed_files.keyce';
        file_put_contents($compressed_file_name, serialize($compressed_data));

        // Envoyer les fichiers compressés à l'utilisateur
        header('Content-Description: File Transfer');
        header('Content-Type: application/octet-stream');
        header('Content-Disposition: attachment; filename="' . basename($compressed_file_name) . '"');
        header('Expires: 0');
        header('Cache-Control: must-revalidate');
        header('Pragma: public');
        header('Content-Length: ' . filesize($compressed_file_name));
        readfile($compressed_file_name);

        // Supprimer le fichier temporaire
        unlink($compressed_file_name);
        exit;
    }

    // Fonctions PHP pour la compression de Huffman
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

    function buildFrequencyTable($data) {
        $frequency = [];
        $length = strlen($data);
        for ($i = 0; $i < $length; $i++) {
            $byte = $data[$i];
            if (isset($frequency[$byte])) {
                $frequency[$byte]++;
            } else {
                $frequency[$byte] = 1;
            }
        }
        return $frequency;
    }

    function buildHuffmanTree($frequency) {
        $nodes = [];
        foreach ($frequency as $byte => $freq) {
            $nodes[] = new HuffmanNode($byte, $freq);
        }

        while (count($nodes) > 1) {
            usort($nodes, function($a, $b) {
                return $a->freq - $b->freq;
            });

            $left = array_shift($nodes);
            $right = array_shift($nodes);

            $merge = new HuffmanNode(null, $left->freq + $right->freq);
            $merge->left = $left;
            $merge->right = $right;

            $nodes[] = $merge;
        }

        return $nodes[0];
    }

    function buildCodes($node, &$codes, $code = '') {
        if (!$node) return;

        if (!$node->left && !$node->right) {
            $codes[$node->byte] = $code;
        }

        buildCodes($node->left, $codes, $code . '0');
        buildCodes($node->right, $codes, $code . '1');
    }

    function huffmanCompress($data) {
        $frequency = buildFrequencyTable($data);
        $huffmanTree = buildHuffmanTree($frequency);
        $codes = [];
        buildCodes($huffmanTree, $codes);

        $encodedData = '';
        $length = strlen($data);
        for ($i = 0; $i < $length; $i++) {
            $encodedData .= $codes[$data[$i]];
        }

        return [
            'encodedData' => $encodedData,
            'codes' => $codes
        ];
    }

    function compressFiles($files) {
        $compressed_files = [];
        foreach ($files['name'] as $index => $name) {
            $file_content = file_get_contents($files['tmp_name'][$index]);
            $compressionResult = huffmanCompress($file_content);
            $compressed_files[] = [
                'name' => $name,
                'data' => $compressionResult['encodedData']
            ];
        }

        $compressed_data = [
            'files' => $compressed_files,
            'codes' => $compressionResult['codes']
        ];

        return $compressed_data;
    }
    ?>
</body>
</html>
