<!DOCTYPE html>
<html lang="fr">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Compression de Plusieurs Fichiers</title>
  <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0-alpha1/dist/css/bootstrap.min.css" rel="stylesheet">
  <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.4/css/all.min.css" rel="stylesheet">
  <style>
    body {
      background-color: #f8f9fa;
    }
    .navbar {
      background-color: #007bff;
    }
    .navbar a {
      color: white;
    }
    .container {
      margin-top: 50px;
    }
  </style>
</head>
<body>

  <!-- Navbar -->
  <nav class="navbar navbar-expand-lg navbar-dark">
    <div class="container-fluid">
      <a class="navbar-brand" href="#">CompressionTools</a>
      <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarNav" aria-controls="navbarNav" aria-expanded="false" aria-label="Toggle navigation">
        <span class="navbar-toggler-icon"></span>
      </button>
      <div class="collapse navbar-collapse" id="navbarNav">
        <ul class="navbar-nav ms-auto">
          <li class="nav-item">
            <a class="nav-link active" aria-current="page" href="index.html"><i class="fas fa-home"></i> Accueil</a>
          </li>
          <li class="nav-item">
            <a class="nav-link" href="guide.html"><i class="fas fa-book"></i> Guide</a>
          </li>
          <li class="nav-item">
            <a class="nav-link" href="description.html"><i class="fas fa-info-circle"></i> Description</a>
          </li>
        </ul>
      </div>
    </div>
  </nav>

  <!-- Contenu Principal -->
  <div class="container text-center">
    <h2>Compresser plusieurs fichiers</h2>
    <form action="" method="post" enctype="multipart/form-data">
      <div class="mb-3">
        <label for="files" class="form-label">Sélectionnez les fichiers à compresser :</label>
        <input class="form-control" type="file" id="files" name="files[]" multiple required>
      </div>
      <button type="submit" class="btn btn-primary">Compresser</button>
    </form>
  </div>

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
      $compressed_files = compressFiles($files);

      // Sauvegarder les fichiers compressés dans le sous-dossier 'multiple'
      $multiple_dir = 'multiple';
      if (!is_dir($multiple_dir)) {
          mkdir($multiple_dir, 0777, true);
      }

      foreach ($compressed_files as $compressed_file) {
          $compressed_file_name = $multiple_dir . '/' . 'compressed_' . pathinfo($compressed_file['name'], PATHINFO_FILENAME) . '.keyce';
          file_put_contents($compressed_file_name, serialize(['data' => $compressed_file['data']['encodedData'], 'codes' => $compressed_file['data']['codes'], 'metadata' => $compressed_file['metadata']]));
      }

      // Rediriger vers la page des résultats
      header('Location: results.php');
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
          $metadata = [
              'original_name' => $name,
              'original_size' => $files['size'][$index],
              'original_type' => $files['type'][$index]
          ];
          $compressed_files[] = [
              'name' => $name,
              'data' => $compressionResult,
              'metadata' => $metadata
          ];
      }

      return $compressed_files;
  }
  ?>

  <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0-alpha1/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
