# export_feuil2_to_pdf.ps1
# Chemin d'accès au fichier Excel (dans le même répertoire que le script PowerShell)
$filePath = Join-Path -Path $PSScriptRoot -ChildPath "finance.xlsx"
# Créer le dossier "recu" s'il n'existe pas
$outputDir = Join-Path -Path $PSScriptRoot -ChildPath "recu"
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
