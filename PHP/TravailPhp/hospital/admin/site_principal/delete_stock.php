<?php
include "db_conn.php";
$id = $_GET["id"];
$sql = "DELETE FROM `stock` WHERE id = $id";
$result = mysqli_query($conn, $sql);

if ($result) {
  header("Location: stock.php.php?msg=Data deleted successfully");
} else {
  echo "Failed: " . mysqli_error($conn);
}
