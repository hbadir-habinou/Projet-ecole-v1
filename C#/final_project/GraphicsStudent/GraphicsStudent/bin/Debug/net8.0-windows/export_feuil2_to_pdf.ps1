# export_feuil2_to_pdf.ps1

# Obtenir le chemin du dossier de téléchargement de l'utilisateur
$userDownloadsPath = [Environment]::GetFolderPath([Environment+SpecialFolder]::UserProfile) + "\Downloads\students"

# Chemin d'accès au fichier Excel (finance.xlsx dans le même dossier)
$filePath = Join-Path -Path $userDownloadsPath -ChildPath "finance.xlsx"

# Créer le dossier "recu" dans le dossier des téléchargements si il n'existe pas déjà
$outputDir = Join-Path -Path $userDownloadsPath -ChildPath "recu"
if (!(Test-Path -Path $outputDir)) {
    New-Item -ItemType Directory -Path $outputDir
}

# Générer un nom de fichier basé sur la date et l'heure
$date = Get-Date -Format "yyyyMMdd_HHmmss"
$outputPdf = Join-Path -Path $outputDir -ChildPath "Feuil2_$date.pdf"

# Créer une instance Excel
$excel = New-Object -ComObject Excel.Application
$excel.Visible = $false

# Ouvrir le fichier Excel
$workbook = $excel.Workbooks.Open($filePath)

# Sélectionner la Feuil2
$sheet = $workbook.Worksheets.Item("Feuil2")

# Exporter la feuille en PDF (0 pour le format PDF)
$sheet.ExportAsFixedFormat(0, $outputPdf)

# Fermer Excel
$workbook.Close($false)
$excel.Quit()

# Libérer la mémoire
[System.Runtime.Interopservices.Marshal]::ReleaseComObject($excel)
