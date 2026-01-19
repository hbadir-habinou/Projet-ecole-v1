<?php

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

if ($_SERVER['REQUEST_METHOD'] == 'POST' && isset($_FILES['file'])) {
    $file = $_FILES['file'];
    $file_tmp_name = $file['tmp_name'];
    $file_name = $file['name'];
    $file_size = $file['size'];
    $file_type = $file['type'];

    // Lire le contenu du fichier
    $file_content = file_get_contents($file_tmp_name);

    // Appliquer l'algorithme de Huffman
    $compressionResult = huffmanCompress($file_content);
    $compressed_data = $compressionResult['encodedData'];
    $codes = $compressionResult['codes'];

    // Stocker les métadonnées
    $metadata = [
        'original_name' => $file_name,
        'original_size' => $file_size,
        'original_type' => $file_type
    ];

    // Sauvegarder le fichier compressé avec les métadonnées
    $compressed_file_name = 'compressed_' . pathinfo($file_name, PATHINFO_FILENAME) . '.keyce';
    file_put_contents($compressed_file_name, serialize(['data' => $compressed_data, 'codes' => $codes, 'metadata' => $metadata]));

    // Envoyer le fichier compressé à l'utilisateur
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
} else {
    echo "Erreur lors de l'upload du fichier.";
}
?>
