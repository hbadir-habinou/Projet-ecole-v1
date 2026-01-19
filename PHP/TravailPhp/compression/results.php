<!DOCTYPE html>
<html lang="fr">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Résultats de la Compression</title>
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
    <h2>Résultats de la Compression</h2>
    <table class="table table-striped">
      <thead>
        <tr>
          <th>Nom du Fichier</th>
          <th>Taille Originale</th>
          <th>Type de Fichier</th>
          <th>Actions</th>
        </tr>
      </thead>
      <tbody>
        <?php
        $multiple_dir = 'multiple';
        if (is_dir($multiple_dir)) {
            $files = glob($multiple_dir . '/*');
            foreach ($files as $file) {
                $data = unserialize(file_get_contents($file));
                $metadata = $data['metadata'];
                echo '<tr>';
                echo '<td>' . $metadata['original_name'] . '</td>';
                echo '<td>' . $metadata['original_size'] . ' bytes</td>';
                echo '<td>' . $metadata['original_type'] . '</td>';
                echo '<td>';
                echo '<a href="download.php?file=' . basename($file) . '" class="btn btn-success"><i class="fas fa-download"></i> Télécharger</a> ';
                echo '<a href="delete.php?file=' . basename($file) . '" class="btn btn-danger"><i class="fas fa-trash"></i> Supprimer</a>';
                echo '</td>';
                echo '</tr>';
            }
        }
        ?>
      </tbody>
    </table>
    <div class="mb-3">
      <a href="download_all.php" class="btn btn-success"><i class="fas fa-download"></i> Tout Télécharger</a>
      <a href="delete_all.php" class="btn btn-danger"><i class="fas fa-trash"></i> Tout Supprimer</a>
    </div>
  </div>

  <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0-alpha1/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
