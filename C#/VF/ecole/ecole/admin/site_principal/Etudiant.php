<?php
require_once 'db_connect.php';

class Etudiant {
    private $conn;
    private $table_name = "etudiant_infos";

    public $id;
    public $matricule;
    public $nom;
    public $prenom;
    public $image_path;
    public $classe;
    public $email;
    public $email_parent;
    public $date_naissance;

    public function __construct($db) {
        $this->conn = $db;
    }

    public function read() {
        $query = "SELECT * FROM " . $this->table_name . " ORDER BY id DESC";
        $stmt = $this->conn->prepare($query);
        $stmt->execute();
        return $stmt;
    }

    public function create() {
        $query = "INSERT INTO " . $this->table_name . " SET matricule=:matricule, nom=:nom, prenom=:prenom, image_path=:image_path, classe=:classe, email=:email, email_parent=:email_parent, date_naissance=:date_naissance";
        $stmt = $this->conn->prepare($query);

        $this->matricule=htmlspecialchars(strip_tags($this->matricule));
        $this->nom=htmlspecialchars(strip_tags($this->nom));
        $this->prenom=htmlspecialchars(strip_tags($this->prenom));
        $this->image_path=htmlspecialchars(strip_tags($this->image_path));
        $this->classe=htmlspecialchars(strip_tags($this->classe));
        $this->email=htmlspecialchars(strip_tags($this->email));
        $this->email_parent=htmlspecialchars(strip_tags($this->email_parent));
        $this->date_naissance=htmlspecialchars(strip_tags($this->date_naissance));

        $stmt->bindParam(":matricule", $this->matricule);
        $stmt->bindParam(":nom", $this->nom);
        $stmt->bindParam(":prenom", $this->prenom);
        $stmt->bindParam(":image_path", $this->image_path);
        $stmt->bindParam(":classe", $this->classe);
        $stmt->bindParam(":email", $this->email);
        $stmt->bindParam(":email_parent", $this->email_parent);
        $stmt->bindParam(":date_naissance", $this->date_naissance);

        if($stmt->execute()){
            return true;
        }

        return false;
    }

    public function update() {
        $query = "UPDATE " . $this->table_name . " SET matricule=:matricule, nom=:nom, prenom=:prenom, image_path=:image_path, classe=:classe, email=:email, email_parent=:email_parent, date_naissance=:date_naissance WHERE id=:id";
        $stmt = $this->conn->prepare($query);

        $this->matricule=htmlspecialchars(strip_tags($this->matricule));
        $this->nom=htmlspecialchars(strip_tags($this->nom));
        $this->prenom=htmlspecialchars(strip_tags($this->prenom));
        $this->image_path=htmlspecialchars(strip_tags($this->image_path));
        $this->classe=htmlspecialchars(strip_tags($this->classe));
        $this->email=htmlspecialchars(strip_tags($this->email));
        $this->email_parent=htmlspecialchars(strip_tags($this->email_parent));
        $this->date_naissance=htmlspecialchars(strip_tags($this->date_naissance));
        $this->id=htmlspecialchars(strip_tags($this->id));

        $stmt->bindParam(":matricule", $this->matricule);
        $stmt->bindParam(":nom", $this->nom);
        $stmt->bindParam(":prenom", $this->prenom);
        $stmt->bindParam(":image_path", $this->image_path);
        $stmt->bindParam(":classe", $this->classe);
        $stmt->bindParam(":email", $this->email);
        $stmt->bindParam(":email_parent", $this->email_parent);
        $stmt->bindParam(":date_naissance", $this->date_naissance);
        $stmt->bindParam(":id", $this->id);

        if($stmt->execute()){
            return true;
        }

        return false;
    }

    public function delete() {
        $query = "DELETE FROM " . $this->table_name . " WHERE id=:id";
        $stmt = $this->conn->prepare($query);

        $this->id=htmlspecialchars(strip_tags($this->id));

        $stmt->bindParam(":id", $this->id);

        if($stmt->execute()){
            return true;
        }

        return false;
    }
}
?>
