-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Hôte : 127.0.0.1:3306
-- Généré le : mer. 22 jan. 2025 à 21:58
-- Version du serveur : 8.2.0
-- Version de PHP : 8.2.13

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Base de données : `ecole`
--

-- --------------------------------------------------------

--
-- Structure de la table `cours_b1`
--

DROP TABLE IF EXISTS `cours_b1`;
CREATE TABLE IF NOT EXISTS `cours_b1` (
  `id` int NOT NULL AUTO_INCREMENT,
  `matricule_enseignant` varchar(45) DEFAULT NULL,
  `nom_prenom` varchar(45) DEFAULT NULL,
  `nom_cours` varchar(45) DEFAULT NULL,
  `description` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `cours_b1`
--

INSERT INTO `cours_b1` (`id`, `matricule_enseignant`, `nom_prenom`, `nom_cours`, `description`) VALUES
(4, 'B1ENS001', 'PYTHON', 'Fiche de travaux dirigés.docx', 'fghj'),
(3, 'B1ENS001', 'de Abdel', 'all_files.pdf', 'xcxx');

-- --------------------------------------------------------

--
-- Structure de la table `cours_b2`
--

DROP TABLE IF EXISTS `cours_b2`;
CREATE TABLE IF NOT EXISTS `cours_b2` (
  `id` int NOT NULL AUTO_INCREMENT,
  `matricule_enseignant` varchar(45) DEFAULT NULL,
  `nom_prenom` varchar(45) DEFAULT NULL,
  `nom_cours` varchar(45) DEFAULT NULL,
  `description` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `cours_b2`
--

INSERT INTO `cours_b2` (`id`, `matricule_enseignant`, `nom_prenom`, `nom_cours`, `description`) VALUES
(1, 'B2ENS001', 'PYTHON', 'Fiche de travaux dirigés.docx', 'ertyuio');

-- --------------------------------------------------------

--
-- Structure de la table `cours_b3`
--

DROP TABLE IF EXISTS `cours_b3`;
CREATE TABLE IF NOT EXISTS `cours_b3` (
  `id` int NOT NULL AUTO_INCREMENT,
  `matricule_enseignant` varchar(45) DEFAULT NULL,
  `nom_prenom` varchar(45) DEFAULT NULL,
  `nom_cours` varchar(45) DEFAULT NULL,
  `description` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `cours_b3`
--

INSERT INTO `cours_b3` (`id`, `matricule_enseignant`, `nom_prenom`, `nom_cours`, `description`) VALUES
(5, 'B3ENS004', NULL, 'COURS PROGRAMMATION C# [Fomekong Evaris].pdf', 'dfghujikl'),
(4, 'B3ENS003', NULL, 'doc (2).pdf', 'azerty'),
(6, 'B3ENS005', 'de Abdel', 'Mini_projet_en_Langage_C_2024_2025[1].pdf', 'huuui');

-- --------------------------------------------------------

--
-- Structure de la table `emploi_b1`
--

DROP TABLE IF EXISTS `emploi_b1`;
CREATE TABLE IF NOT EXISTS `emploi_b1` (
  `id` int NOT NULL AUTO_INCREMENT,
  `lundi` varchar(45) DEFAULT NULL,
  `mardi` varchar(45) DEFAULT NULL,
  `mercredi` varchar(45) DEFAULT NULL,
  `jeudi` varchar(45) DEFAULT NULL,
  `vendredi` varchar(45) DEFAULT NULL,
  `samedi` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=10 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `emploi_b1`
--

INSERT INTO `emploi_b1` (`id`, `lundi`, `mardi`, `mercredi`, `jeudi`, `vendredi`, `samedi`) VALUES
(6, 'PYTHON|', '|', '|', '|', '|', '|'),
(7, 'NEUROINFORMATIQUE|NEUROINFORMATIQUE', 'ARMES|SQL', 'GGGG|UI DESIGN', 'PYTHON|UI DESIGN', 'NEUROINFORMATIQUE|SQL', '|'),
(8, 'PYTHON|UI DESIGN', 'PYTHON|PYTHON', 'UI DESIGN|', '|', '|', 'PYTHON|'),
(9, 'SQL|SQL', '|', '|', '|', '|', '|');

-- --------------------------------------------------------

--
-- Structure de la table `emploi_b2`
--

DROP TABLE IF EXISTS `emploi_b2`;
CREATE TABLE IF NOT EXISTS `emploi_b2` (
  `id` int NOT NULL,
  `lundi` varchar(45) DEFAULT NULL,
  `mardi` varchar(45) DEFAULT NULL,
  `mercredi` varchar(45) DEFAULT NULL,
  `jeudi` varchar(45) DEFAULT NULL,
  `vendredi` varchar(45) DEFAULT NULL,
  `samedi` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- --------------------------------------------------------

--
-- Structure de la table `emploi_b3`
--

DROP TABLE IF EXISTS `emploi_b3`;
CREATE TABLE IF NOT EXISTS `emploi_b3` (
  `id` int NOT NULL,
  `lundi` varchar(45) DEFAULT NULL,
  `mardi` varchar(45) DEFAULT NULL,
  `mercredi` varchar(45) DEFAULT NULL,
  `jeudi` varchar(45) DEFAULT NULL,
  `vendredi` varchar(45) DEFAULT NULL,
  `samedi` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- --------------------------------------------------------

--
-- Structure de la table `etudiant_infos`
--

DROP TABLE IF EXISTS `etudiant_infos`;
CREATE TABLE IF NOT EXISTS `etudiant_infos` (
  `id` int NOT NULL AUTO_INCREMENT,
  `matricule` varchar(45) DEFAULT NULL,
  `nom` varchar(45) DEFAULT NULL,
  `prenom` varchar(45) DEFAULT NULL,
  `image_path` varchar(45) DEFAULT NULL,
  `classe` varchar(45) DEFAULT NULL,
  `email` varchar(45) DEFAULT NULL,
  `email_parent` varchar(45) DEFAULT NULL,
  `date_naissance` varchar(45) DEFAULT NULL,
  `montant_a_payer` varchar(45) DEFAULT NULL,
  `nom_parent` varchar(45) DEFAULT NULL,
  `solvabilite` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=54 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `etudiant_infos`
--

INSERT INTO `etudiant_infos` (`id`, `matricule`, `nom`, `prenom`, `image_path`, `classe`, `email`, `email_parent`, `date_naissance`, `montant_a_payer`, `nom_parent`, `solvabilite`) VALUES
(39, '24B2001', 'Ram', 'Remington', 'ram.jpg', 'B2', 'ram.remington@gmail.com', 'evelyn.remington@gmail.com', '2007-05-02', '2000000', 'Evelyn Remington', 'INSOLVABLE'),
(37, '24B1010', 'Ken', 'Sudō ', 'hiroshi.jpg', 'B1', 'ken.sudo@gmail.com', 'hiroshi.sudo@gmail.com', '2007-02-02', '1000000', 'Hiroshi Sudō', 'INSOLVABLE'),
(34, '24B1007', 'Yōsuke', 'Hirata', 'hirata.jpg', 'B1', 'yosuke.hirata@gmail.com', 'takashi.hirata@gmail.com', '2006-01-03', '750000', 'Takashi Hirata', 'INSOLVABLE'),
(29, '24B1003', ' Suzune', 'Horikita', 'suzune.jpg', 'B1', 'suzune.horikita@gmail.com', 'ramanabdou507@gmail.com', '2007-01-15', '500000', 'Yūichirō Horikita', 'EN COURS'),
(30, '24B1004', 'Kikyō', 'Kushida', 'kikyo.jpg', 'B1', 'kikyo.kushida@gmail.com', 'yuko.kushida@gmail.com', '2006-05-25', '1000000', 'Yūko Kushida', 'INSOLVABLE'),
(36, '24B1009', 'Rokusuke', 'Kōenji', 'rokusuke.jpg', 'B1', 'rokusuke.koenji@gmail.com', 'daisuke.koenji@gmail.com', '2007-02-02', '1000000', 'Daisuke Kōenji', 'INSOLVABLE'),
(35, '24B1008', 'Honami', ' Ichinose', 'hoami.jpg', 'B1', 'honami.ichinose@gmail.com', 'ayaka.ichinose@gmail.com', '2006-02-03', '1000000', 'Ayaka Ichinose', 'INSOLVABLE'),
(32, '24B1005', 'Kei', ' Karuizawa', 'kei.jpg', 'B1', 'kei.karuizawa@gmail.com', 'hiroshi.karuizawa@gmail.com', '2006-01-01', '1000000', 'Hiroshi Karuizawa', 'INSOLVABLE'),
(33, '24B1006', 'Airi ', 'Sakura', 'airi.jpg', 'B1', 'airi.sakura@gmail.com', 'yumi.sakura@gmail.com', '2006-01-02', '1000000', 'Yumi Sakura', 'INSOLVABLE'),
(27, '24B1001', 'Kiyotaka', 'Kiyotaka Ayanokōji', '3712587.jpg', 'B1', 'kiyotaka.ayanokoji@gmail.com', 'ichiro.ayanokoji@gmail.com', '2006-10-20', '1000000', ' Ichirō Ayanokōji', 'INSOLVABLE'),
(28, '24B1002', 'Arisu', 'Sakayanagi', 'th.jpg', 'B1', 'arisu.sakayanagi@gmail.com', 'issaraman25@gmail.com', '2006-06-12', '0', 'Chisue Sakayanagi', 'SOLVABLE'),
(40, '24B2002', 'Rem', 'Remington', 'rem.jpg', 'B2', 'rem.remington@gmail.com', 'rem.remington@gmail.com', '2007-05-02', '2000000', 'Evelyn Remington', 'INSOLVABLE'),
(41, '24B2003', 'Emilia', 'Silvershine', 'emilia.jpg', 'B2', 'emilia.silvershine@gmail.com', 'lila.silvershine@gmail.com', '2005-04-02', '2000000', ' Lila Silvershine', 'INSOLVABLE'),
(42, '24B2004', 'Natsuki', 'Subaru', 'natsuki.jpg', 'B2', 'subaru.natsuki@gmail.com', 'aiko.natsuki@gmail.com', '2005-06-02', '2000000', 'Aiko Natsuki', 'INSOLVABLE'),
(43, '24B2005', 'Felt', 'Renwick', 'felt.jpg', 'B2', 'felt.renwick@gmail.com', 'eamon.renwick@gmail.com', '2007-05-02', '2000000', 'Eamon Renwick', 'INSOLVABLE'),
(44, '24B2006', 'Crusch', 'Karsten', 'Crusch.jpg', 'B2', 'crusch.karsten@gmail.com', 'torvald.karsten@gmail.com', '2007-05-05', '1800000', 'Torvald Karsten', 'INSOLVABLE'),
(45, '24B2007', 'Reinhard', 'Van Astrea', 'rei.jpg', 'B2', 'reinhard.astrea@gmail.com', 'lumia.astrea@gmail.com', '2003-04-01', '2000000', 'Lumia Astrea', 'INSOLVABLE'),
(46, '24B3001', ' Kanao', 'Tsuyuri', 'kanao.jpg', 'B3', 'issaraman68@gmail.com', 'issaraman25@gmail.com', '2003-02-01', '3000000', 'Mina Tsuyuri', 'INSOLVABLE'),
(47, '24B3002', 'Inosuke', 'Hashibira', 'inosuke.jpg', 'B3', 'ramanabdou507@gmail.com', 'palestine01gaza@gmail.com', '2004-01-01', '3000000', 'Kotoha Hashibira', 'INSOLVABLE'),
(48, '24B3003', 'Zenitsu', 'Agatsuma', 'zenitsu.jpg', 'B3', 'zenitsu.agatsuma@gmail.com', 'yuko.agatsuma@gmail.com', '2006-04-02', '3000000', 'Yuko Agatsuma', 'INSOLVABLE'),
(49, '24B3004', ' Kamado', 'Tanjiro', 'tanjiro.jpg', 'B3', 'tanjiro.kamado@gmail.com', 'kie.kamado@gmail.com', '2004-12-25', '3000000', 'Kie Kamado', 'INSOLVABLE'),
(50, '24B3005', ' Nezuko', ' Kamado', 'Nezuko.jpg', 'B3', 'nezuko.kamado@gmail.com', 'kie.kamado@gmail.com', '2005-12-18', '3000000', 'Kie Kamado', 'INSOLVABLE'),
(52, '25B1001', 'Uranium', 'fghjklm', 'Capture d’écran (26).png', 'B1', 'issaraman25@gmail.com', 'hiroshi.karuizawa@gmail.com', '2008-06-11', '850000', 'Evelyn Remington', 'INSOLVABLE');

-- --------------------------------------------------------

--
-- Structure de la table `exam_b1`
--

DROP TABLE IF EXISTS `exam_b1`;
CREATE TABLE IF NOT EXISTS `exam_b1` (
  `id` int NOT NULL AUTO_INCREMENT,
  `matricule_etudiant` varchar(45) DEFAULT NULL,
  `nom` varchar(45) DEFAULT NULL,
  `prenom` varchar(45) DEFAULT NULL,
  `SQL` float DEFAULT NULL,
  `PYTHON` float DEFAULT NULL,
  `UI DESIGN` float DEFAULT NULL,
  `NEUROINFORMATIQUE` float DEFAULT NULL,
  `GGGG` float DEFAULT NULL,
  `ARMES` float DEFAULT NULL,
  `QUATUM` float DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `exam_b1`
--

INSERT INTO `exam_b1` (`id`, `matricule_etudiant`, `nom`, `prenom`, `SQL`, `PYTHON`, `UI DESIGN`, `NEUROINFORMATIQUE`, `GGGG`, `ARMES`, `QUATUM`) VALUES
(1, '24B1010', 'Ken', 'Sudō ', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(2, '24B1007', 'Yōsuke', 'Hirata', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(3, '24B1003', ' Suzune', 'Horikita', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(4, '24B1004', 'Kikyō', 'Kushida', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(5, '24B1009', 'Rokusuke', 'Kōenji', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(6, '24B1008', 'Honami', ' Ichinose', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(7, '24B1005', 'Kei', ' Karuizawa', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(8, '24B1006', 'Airi ', 'Sakura', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(9, '24B1001', 'Kiyotaka', 'Kiyotaka Ayanokōji', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(10, '24B1002', 'Arisu', 'Sakayanagi', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(11, '25B1001', 'Uranium', 'fghjklm', NULL, NULL, NULL, NULL, NULL, NULL, NULL);

-- --------------------------------------------------------

--
-- Structure de la table `exam_b2`
--

DROP TABLE IF EXISTS `exam_b2`;
CREATE TABLE IF NOT EXISTS `exam_b2` (
  `id` int NOT NULL AUTO_INCREMENT,
  `matricule_etudiant` varchar(45) DEFAULT NULL,
  `nom` varchar(45) DEFAULT NULL,
  `prenom` varchar(45) DEFAULT NULL,
  `STRUCTURES DE DONNéES ET ALGORITHMES` float DEFAULT NULL,
  `DEEPLEARNING` float DEFAULT NULL,
  `ORACLE` float DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `exam_b2`
--

INSERT INTO `exam_b2` (`id`, `matricule_etudiant`, `nom`, `prenom`, `STRUCTURES DE DONNéES ET ALGORITHMES`, `DEEPLEARNING`, `ORACLE`) VALUES
(1, '24B2001', 'Ram', 'Remington', NULL, NULL, NULL),
(2, '24B2002', 'Rem', 'Remington', NULL, NULL, NULL),
(3, '24B2003', 'Emilia', 'Silvershine', NULL, NULL, NULL),
(4, '24B2004', 'Natsuki', 'Subaru', NULL, NULL, NULL),
(5, '24B2005', 'Felt', 'Renwick', NULL, NULL, NULL),
(6, '24B2006', 'Crusch', 'Karsten', NULL, NULL, NULL),
(7, '24B2007', 'Reinhard', 'Van Astrea', NULL, NULL, NULL);

-- --------------------------------------------------------

--
-- Structure de la table `exam_b3`
--

DROP TABLE IF EXISTS `exam_b3`;
CREATE TABLE IF NOT EXISTS `exam_b3` (
  `id` int NOT NULL AUTO_INCREMENT,
  `matricule_etudiant` varchar(45) DEFAULT NULL,
  `nom` varchar(45) DEFAULT NULL,
  `prenom` varchar(45) DEFAULT NULL,
  `ANALYSE ET VISUALISATION DE DONNéES` float DEFAULT NULL,
  `DéTECTION D’ANOMALIES ET SéCURITé NATIONALE` float DEFAULT NULL,
  `ÉTHIQUE ET IA RESPONSABLE` float DEFAULT NULL,
  `PROGRAMMATION ORIENTéE OBJET` float DEFAULT NULL,
  `TECHNOPOLITIQUE` float DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `exam_b3`
--

INSERT INTO `exam_b3` (`id`, `matricule_etudiant`, `nom`, `prenom`, `ANALYSE ET VISUALISATION DE DONNéES`, `DéTECTION D’ANOMALIES ET SéCURITé NATIONALE`, `ÉTHIQUE ET IA RESPONSABLE`, `PROGRAMMATION ORIENTéE OBJET`, `TECHNOPOLITIQUE`) VALUES
(1, '24B3001', ' Kanao', 'Tsuyuri', 16, 18, 16, 16, 20),
(2, '24B3002', 'Inosuke', 'Hashibira', 13, 15, 15.5, 19, 18),
(3, '24B3003', 'Zenitsu', 'Agatsuma', NULL, NULL, NULL, NULL, NULL),
(4, '24B3004', ' Kamado', 'Tanjiro', NULL, NULL, NULL, NULL, NULL),
(5, '24B3005', ' Nezuko', ' Kamado', NULL, NULL, NULL, NULL, NULL);

-- --------------------------------------------------------

--
-- Structure de la table `matiere_prof`
--

DROP TABLE IF EXISTS `matiere_prof`;
CREATE TABLE IF NOT EXISTS `matiere_prof` (
  `id` int NOT NULL AUTO_INCREMENT,
  `matricule_enseignant` varchar(45) DEFAULT NULL,
  `nom_prenom` varchar(45) DEFAULT NULL,
  `nom_matiere` varchar(45) DEFAULT NULL,
  `login_enseignant` varchar(45) DEFAULT NULL,
  `password_enseignant` varchar(45) DEFAULT NULL,
  `nb_seance` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=32 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `matiere_prof`
--

INSERT INTO `matiere_prof` (`id`, `matricule_enseignant`, `nom_prenom`, `nom_matiere`, `login_enseignant`, `password_enseignant`, `nb_seance`) VALUES
(25, 'ENSkeyce0002', '                        All Might            ', 'DEEPLEARNING', 'B2ENS002', 'keyce', '08'),
(24, 'ENSkeyce0002', '                        All Might            ', 'UI DESIGN', 'B1ENS003', 'keyce', '0'),
(23, 'ENSkeyce0001', '                        Shota Aizawa         ', 'STRUCTURES DE DONNéES ET ALGORITHMES', 'B2ENS001', 'keyce', '05'),
(22, 'ENSkeyce0002', '                        All Might            ', 'PROGRAMMATION ORIENTéE OBJET', 'B3ENS004', 'keyce', '04'),
(21, 'ENSkeyce0001', '                        Shota Aizawa         ', 'ÉTHIQUE ET IA RESPONSABLE', 'B3ENS003', 'keyce', '03'),
(20, 'ENSkeyce0002', '                        All Might            ', 'DéTECTION D’ANOMALIES ET SéCURITé NATIONALE', 'B3ENS002', 'keyce', '02'),
(19, 'ENSkeyce0003', '                        Kuro Sensei          ', 'ANALYSE ET VISUALISATION DE DONNéES', 'B3ENS001', 'keyce', '01'),
(17, 'ENSkeyce0003', '                        Kuro Sensei          ', 'SQL', 'B1ENS001', 'keyce', '4'),
(18, 'ENSkeyce0002', '                        All Might            ', 'PYTHON', 'B1ENS002', 'keyce', '2'),
(26, 'ENSkeyce0001', '                        Shota Aizawa         ', 'NEUROINFORMATIQUE', 'B1ENS004', 'B1ENS004', '4'),
(27, 'ENSkeyce0003', '                        Kuro Sensei          ', 'TECHNOPOLITIQUE', 'B3ENS005', 'keyce', '8'),
(28, 'ENSkeyce0002', '                        All Might            ', 'GGGG', 'B1ENS005', 'keyce', '5'),
(29, 'ENSkeyce0001', '                        Shota Aizawa         ', 'ARMES', 'B1ENS006', 'B1ENS006', '8'),
(30, 'ENSkeyce0004', '                        Kurata Senseo        ', 'QUATUM', 'B1ENS007', 'keyce', '2'),
(31, 'ENSkeyce0003', '                        Kuro Sensei          ', 'ORACLE', 'B2ENS003', 'B2ENS003', '13');

-- --------------------------------------------------------

--
-- Structure de la table `note_b1`
--

DROP TABLE IF EXISTS `note_b1`;
CREATE TABLE IF NOT EXISTS `note_b1` (
  `id` int NOT NULL AUTO_INCREMENT,
  `matricule_etudiant` varchar(45) DEFAULT NULL,
  `nom` varchar(45) DEFAULT NULL,
  `prenom` varchar(45) DEFAULT NULL,
  `SQL` float DEFAULT NULL,
  `PYTHON` float DEFAULT NULL,
  `UI DESIGN` float DEFAULT NULL,
  `NEUROINFORMATIQUE` float DEFAULT NULL,
  `GGGG` float DEFAULT NULL,
  `ARMES` float DEFAULT NULL,
  `QUATUM` float DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `note_b1`
--

INSERT INTO `note_b1` (`id`, `matricule_etudiant`, `nom`, `prenom`, `SQL`, `PYTHON`, `UI DESIGN`, `NEUROINFORMATIQUE`, `GGGG`, `ARMES`, `QUATUM`) VALUES
(1, '24B1010', 'Ken', 'Sudō ', 15, 16, 18, NULL, 18, NULL, NULL),
(2, '24B1007', 'Yōsuke', 'Hirata', 18, 14, 16, NULL, 16, NULL, NULL),
(3, '24B1003', ' Suzune', 'Horikita', 16, 19, 20, NULL, 20, NULL, NULL),
(4, '24B1004', 'Kikyō', 'Kushida', 19, 16, 14, NULL, 14, NULL, NULL),
(5, '24B1009', 'Rokusuke', 'Kōenji', 20, 5, 16, NULL, 16, NULL, NULL),
(6, '24B1008', 'Honami', ' Ichinose', 16, 16, 19, NULL, 19, NULL, NULL),
(7, '24B1005', 'Kei', ' Karuizawa', 13, 15, 16, NULL, 16, NULL, NULL),
(8, '24B1006', 'Airi ', 'Sakura', 13, 15, 16, NULL, 16, NULL, NULL),
(9, '24B1001', 'Kiyotaka', 'Kiyotaka Ayanokōji', 16, 18, 20, NULL, 20, NULL, NULL),
(10, '24B1002', 'Arisu', 'Sakayanagi', 19.5, 18, 20, NULL, 20, NULL, NULL),
(11, '25B1001', 'Uranium', 'fghjklm', NULL, NULL, NULL, NULL, NULL, NULL, NULL);

-- --------------------------------------------------------

--
-- Structure de la table `note_b2`
--

DROP TABLE IF EXISTS `note_b2`;
CREATE TABLE IF NOT EXISTS `note_b2` (
  `id` int NOT NULL AUTO_INCREMENT,
  `matricule_etudiant` varchar(45) DEFAULT NULL,
  `nom` varchar(45) DEFAULT NULL,
  `prenom` varchar(45) DEFAULT NULL,
  `STRUCTURES DE DONNéES ET ALGORITHMES` float DEFAULT NULL,
  `DEEPLEARNING` float DEFAULT NULL,
  `ORACLE` float DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=15 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `note_b2`
--

INSERT INTO `note_b2` (`id`, `matricule_etudiant`, `nom`, `prenom`, `STRUCTURES DE DONNéES ET ALGORITHMES`, `DEEPLEARNING`, `ORACLE`) VALUES
(8, '24B2001', 'Ram', 'Remington', 12, 15, NULL),
(9, '24B2002', 'Rem', 'Remington', 15, NULL, NULL),
(10, '24B2003', 'Emilia', 'Silvershine', 20, NULL, NULL),
(11, '24B2004', 'Natsuki', 'Subaru', 18, NULL, NULL),
(12, '24B2005', 'Felt', 'Renwick', 13, NULL, NULL),
(13, '24B2006', 'Crusch', 'Karsten', 15, NULL, NULL),
(14, '24B2007', 'Reinhard', 'Van Astrea', 16, NULL, NULL);

-- --------------------------------------------------------

--
-- Structure de la table `note_b3`
--

DROP TABLE IF EXISTS `note_b3`;
CREATE TABLE IF NOT EXISTS `note_b3` (
  `id` int NOT NULL AUTO_INCREMENT,
  `matricule_etudiant` varchar(45) DEFAULT NULL,
  `nom` varchar(45) DEFAULT NULL,
  `prenom` varchar(45) DEFAULT NULL,
  `ANALYSE ET VISUALISATION DE DONNéES` float DEFAULT NULL,
  `DéTECTION D’ANOMALIES ET SéCURITé NATIONALE` float DEFAULT NULL,
  `ÉTHIQUE ET IA RESPONSABLE` float DEFAULT NULL,
  `PROGRAMMATION ORIENTéE OBJET` float DEFAULT NULL,
  `TECHNOPOLITIQUE` float DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=14 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `note_b3`
--

INSERT INTO `note_b3` (`id`, `matricule_etudiant`, `nom`, `prenom`, `ANALYSE ET VISUALISATION DE DONNéES`, `DéTECTION D’ANOMALIES ET SéCURITé NATIONALE`, `ÉTHIQUE ET IA RESPONSABLE`, `PROGRAMMATION ORIENTéE OBJET`, `TECHNOPOLITIQUE`) VALUES
(6, '24B3001', ' Kanao', 'Tsuyuri', 14, 20, 20, 16, 19),
(7, '24B3002', 'Inosuke', 'Hashibira', 15, 14, 12, 11, 18),
(11, '24B3003', 'Zenitsu', 'Agatsuma', NULL, NULL, NULL, NULL, NULL),
(12, '24B3004', ' Kamado', 'Tanjiro', NULL, NULL, NULL, NULL, NULL),
(13, '24B3005', ' Nezuko', ' Kamado', NULL, NULL, NULL, NULL, NULL);

-- --------------------------------------------------------

--
-- Structure de la table `prof`
--

DROP TABLE IF EXISTS `prof`;
CREATE TABLE IF NOT EXISTS `prof` (
  `id` int NOT NULL AUTO_INCREMENT,
  `matricule_enseignant` varchar(100) NOT NULL,
  `NomPrenom` varchar(100) NOT NULL,
  `adresse_mail` varchar(100) NOT NULL,
  `date_naissance` date NOT NULL,
  `image_path` varchar(100) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `matricule_enseignant` (`matricule_enseignant`)
) ENGINE=MyISAM AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `prof`
--

INSERT INTO `prof` (`id`, `matricule_enseignant`, `NomPrenom`, `adresse_mail`, `date_naissance`, `image_path`) VALUES
(1, 'ENSkeyce0001', 'Shota Aizawa', 'aizawa507@gmail.com', '1995-02-01', 'aizawa.jpg'),
(2, 'ENSkeyce0002', 'All Might', 'all.might@gmail.com', '1990-01-01', 'alll.jpg'),
(3, 'ENSkeyce0003', 'Kuro Sensei', 'kuro.sensei507@gmail.com', '1997-05-01', 'teacher (1).png'),
(4, 'ENSkeyce0004', 'Kurata Senseo', 'kurata45v@gmail.com', '2000-02-01', 'Capture d’écran (24).png');

-- --------------------------------------------------------

--
-- Structure de la table `releve_hash`
--

DROP TABLE IF EXISTS `releve_hash`;
CREATE TABLE IF NOT EXISTS `releve_hash` (
  `id` int NOT NULL AUTO_INCREMENT,
  `matricule_etudiant` varchar(45) DEFAULT NULL,
  `nom` varchar(45) DEFAULT NULL,
  `prenom` varchar(45) DEFAULT NULL,
  `hash` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=19 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `releve_hash`
--

INSERT INTO `releve_hash` (`id`, `matricule_etudiant`, `nom`, `prenom`, `hash`) VALUES
(1, '24B3001', ' Kanao', 'Tsuyuri', '1034e58b2f98ff91acb2a2fa93f56210'),
(2, '24B3002', 'Inosuke', 'Hashibira', 'd20d71fa61d78d6f3ed2913357a89ba4'),
(3, '24B3003', 'Zenitsu', 'Agatsuma', 'f9e30ccca55c1f27949f569f541c12b1'),
(4, '24B3004', ' Kamado', 'Tanjiro', '60430b7b07c7479387b7a06fd3f771e0'),
(5, '24B3005', ' Nezuko', ' Kamado', '3797e954e50ecf1c7ce761119394ed86'),
(6, '24B3001', ' Kanao', 'Tsuyuri', '3842201a589a93ca2251738f6854688b'),
(7, '24B3002', 'Inosuke', 'Hashibira', '376dda5ad6c6d16e72197a1a1b4c314e'),
(8, '24B3003', 'Zenitsu', 'Agatsuma', 'b711de7e1ffa835c123b2c539f5eb128'),
(9, '24B3004', ' Kamado', 'Tanjiro', 'a75cc2a918ffb7a7c896f17b748c7f3e'),
(10, '24B3005', ' Nezuko', ' Kamado', '8d4e8577caff515c1b4c4eea0c3c98e1'),
(11, '24B3001', ' Kanao', 'Tsuyuri', 'b1f6d7da7bc81f8562e48eeef092ffd2'),
(12, '24B3002', 'Inosuke', 'Hashibira', '2f0e5bb997228ccc6ca388daca5edef1'),
(13, '24B3001', ' Kanao', 'Tsuyuri', '0938bd7bd4d1bb8a2ba8c27f8779f45d'),
(14, '24B3002', 'Inosuke', 'Hashibira', '8c912b2251486dd95918a8fbeb6b04f7'),
(15, '24B3001', ' Kanao', 'Tsuyuri', '35c8d0011f61975717e2953ed0ee16e6'),
(16, '24B3002', 'Inosuke', 'Hashibira', 'e61f47d347979dcf569c3e4397f6281d'),
(17, '24B3001', ' Kanao', 'Tsuyuri', '3f4561f7fd6e65c2014cc89825787633'),
(18, '24B3002', 'Inosuke', 'Hashibira', '8b6be90647da044617bc1ba98d5e93e9');

-- --------------------------------------------------------

--
-- Structure de la table `releve_signature`
--

DROP TABLE IF EXISTS `releve_signature`;
CREATE TABLE IF NOT EXISTS `releve_signature` (
  `id` int NOT NULL AUTO_INCREMENT,
  `matricule_etudiant` varchar(50) NOT NULL,
  `nom` varchar(100) NOT NULL,
  `prenom` varchar(100) NOT NULL,
  `signature` varchar(64) NOT NULL,
  `created_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=45 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `releve_signature`
--

INSERT INTO `releve_signature` (`id`, `matricule_etudiant`, `nom`, `prenom`, `signature`, `created_at`) VALUES
(13, '24B3001', ' Kanao', 'Tsuyuri', '', '2025-01-18 01:46:26'),
(14, '24B3002', 'Inosuke', 'Hashibira', '', '2025-01-18 01:46:33'),
(11, '24B3001', ' Kanao', 'Tsuyuri', '', '2025-01-18 01:45:31'),
(12, '24B3002', 'Inosuke', 'Hashibira', '', '2025-01-18 01:45:38'),
(10, '24B3002', 'Inosuke', 'Hashibira', '2dd52115c2d10f709bd4a05c3d7e99caf1eaff47f4f1a32540c7dcf85559796d', '2025-01-11 08:50:01'),
(9, '24B3001', ' Kanao', 'Tsuyuri', '4935c0358847d742eae4cc1cf502a44407027f3870401830b5fafd20b5b722cb', '2025-01-11 08:49:46'),
(8, '24B3002', 'Inosuke', 'Hashibira', '2dd52115c2d10f709bd4a05c3d7e99caf1eaff47f4f1a32540c7dcf85559796d', '2025-01-06 20:56:59'),
(7, '24B3001', ' Kanao', 'Tsuyuri', '4935c0358847d742eae4cc1cf502a44407027f3870401830b5fafd20b5b722cb', '2025-01-06 20:56:45'),
(15, '24B3001', ' Kanao', 'Tsuyuri', '', '2025-01-18 01:59:24'),
(16, '24B3002', 'Inosuke', 'Hashibira', '', '2025-01-18 01:59:28'),
(17, '24B3001', ' Kanao', 'Tsuyuri', '4935c0358847d742eae4cc1cf502a44407027f3870401830b5fafd20b5b722cb', '2025-01-18 02:01:14'),
(18, '24B3002', 'Inosuke', 'Hashibira', '2dd52115c2d10f709bd4a05c3d7e99caf1eaff47f4f1a32540c7dcf85559796d', '2025-01-18 02:01:20'),
(19, '24B3001', ' Kanao', 'Tsuyuri', '4935c0358847d742eae4cc1cf502a44407027f3870401830b5fafd20b5b722cb', '2025-01-20 13:43:46'),
(20, '24B3002', 'Inosuke', 'Hashibira', '2dd52115c2d10f709bd4a05c3d7e99caf1eaff47f4f1a32540c7dcf85559796d', '2025-01-20 13:43:57'),
(21, '24B3001', ' Kanao', 'Tsuyuri', '4935c0358847d742eae4cc1cf502a44407027f3870401830b5fafd20b5b722cb', '2025-01-20 16:01:16'),
(22, '24B3002', 'Inosuke', 'Hashibira', '2dd52115c2d10f709bd4a05c3d7e99caf1eaff47f4f1a32540c7dcf85559796d', '2025-01-20 16:02:19'),
(23, '24B3001', ' Kanao', 'Tsuyuri', '4935c0358847d742eae4cc1cf502a44407027f3870401830b5fafd20b5b722cb', '2025-01-21 03:38:45'),
(24, '24B3002', 'Inosuke', 'Hashibira', '2dd52115c2d10f709bd4a05c3d7e99caf1eaff47f4f1a32540c7dcf85559796d', '2025-01-21 03:38:55'),
(25, '24B3001', ' Kanao', 'Tsuyuri', '4935c0358847d742eae4cc1cf502a44407027f3870401830b5fafd20b5b722cb', '2025-01-21 04:06:16'),
(26, '24B3002', 'Inosuke', 'Hashibira', '2dd52115c2d10f709bd4a05c3d7e99caf1eaff47f4f1a32540c7dcf85559796d', '2025-01-21 04:06:25'),
(27, '24B3001', ' Kanao', 'Tsuyuri', '4935c0358847d742eae4cc1cf502a44407027f3870401830b5fafd20b5b722cb', '2025-01-21 06:50:45'),
(28, '24B3002', 'Inosuke', 'Hashibira', '2dd52115c2d10f709bd4a05c3d7e99caf1eaff47f4f1a32540c7dcf85559796d', '2025-01-21 06:50:58'),
(29, '24B3001', ' Kanao', 'Tsuyuri', '4935c0358847d742eae4cc1cf502a44407027f3870401830b5fafd20b5b722cb', '2025-01-21 11:47:38'),
(30, '24B3002', 'Inosuke', 'Hashibira', '2dd52115c2d10f709bd4a05c3d7e99caf1eaff47f4f1a32540c7dcf85559796d', '2025-01-21 11:47:52'),
(31, '24B3001', ' Kanao', 'Tsuyuri', '4935c0358847d742eae4cc1cf502a44407027f3870401830b5fafd20b5b722cb', '2025-01-21 11:50:47'),
(32, '24B3002', 'Inosuke', 'Hashibira', '2dd52115c2d10f709bd4a05c3d7e99caf1eaff47f4f1a32540c7dcf85559796d', '2025-01-21 11:51:00'),
(33, '24B3001', ' Kanao', 'Tsuyuri', '4935c0358847d742eae4cc1cf502a44407027f3870401830b5fafd20b5b722cb', '2025-01-21 11:51:10'),
(34, '24B3002', 'Inosuke', 'Hashibira', '2dd52115c2d10f709bd4a05c3d7e99caf1eaff47f4f1a32540c7dcf85559796d', '2025-01-21 11:51:23'),
(35, '24B3001', ' Kanao', 'Tsuyuri', '4935c0358847d742eae4cc1cf502a44407027f3870401830b5fafd20b5b722cb', '2025-01-21 12:41:37'),
(36, '24B3002', 'Inosuke', 'Hashibira', '2dd52115c2d10f709bd4a05c3d7e99caf1eaff47f4f1a32540c7dcf85559796d', '2025-01-21 12:41:49'),
(37, '24B3001', ' Kanao', 'Tsuyuri', '4935c0358847d742eae4cc1cf502a44407027f3870401830b5fafd20b5b722cb', '2025-01-21 12:44:42'),
(38, '24B3002', 'Inosuke', 'Hashibira', '2dd52115c2d10f709bd4a05c3d7e99caf1eaff47f4f1a32540c7dcf85559796d', '2025-01-21 12:44:54'),
(39, '24B3001', ' Kanao', 'Tsuyuri', '4935c0358847d742eae4cc1cf502a44407027f3870401830b5fafd20b5b722cb', '2025-01-21 14:02:51'),
(40, '24B3002', 'Inosuke', 'Hashibira', '2dd52115c2d10f709bd4a05c3d7e99caf1eaff47f4f1a32540c7dcf85559796d', '2025-01-21 14:03:06'),
(41, '24B3001', ' Kanao', 'Tsuyuri', '4935c0358847d742eae4cc1cf502a44407027f3870401830b5fafd20b5b722cb', '2025-01-21 14:07:54'),
(42, '24B3002', 'Inosuke', 'Hashibira', '2dd52115c2d10f709bd4a05c3d7e99caf1eaff47f4f1a32540c7dcf85559796d', '2025-01-21 14:08:06'),
(43, '24B3001', ' Kanao', 'Tsuyuri', '4935c0358847d742eae4cc1cf502a44407027f3870401830b5fafd20b5b722cb', '2025-01-21 14:13:12'),
(44, '24B3002', 'Inosuke', 'Hashibira', '2dd52115c2d10f709bd4a05c3d7e99caf1eaff47f4f1a32540c7dcf85559796d', '2025-01-21 14:13:22');

-- --------------------------------------------------------

--
-- Structure de la table `student_compte`
--

DROP TABLE IF EXISTS `student_compte`;
CREATE TABLE IF NOT EXISTS `student_compte` (
  `id` int NOT NULL AUTO_INCREMENT,
  `matricule` varchar(45) DEFAULT NULL,
  `password` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=52 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `student_compte`
--

INSERT INTO `student_compte` (`id`, `matricule`, `password`) VALUES
(48, '24B3005', '24B3005'),
(47, '24B3004', 'keyce'),
(46, '24B3003', '24B3003'),
(45, '24B3002', '24B3002'),
(44, '24B3001', 'keyce'),
(43, '24B2007', '24B2007'),
(42, '24B2006', '24B2006'),
(41, '24B2005', '24B2005'),
(40, '24B2004', '24B2004'),
(39, '24B2003', '24B2003'),
(38, '24B2002', '24B2002'),
(37, '24B2001', 'keyce'),
(36, '24B1011', '24B1011'),
(35, '24B1010', '24B1010'),
(34, '24B1009', '24B1009'),
(33, '24B1008', 'keyce'),
(32, '24B1007', '24B1007'),
(31, '24B1006', '24B1006'),
(30, '24B1005', '24B1005'),
(29, '24B1005', 'keyce'),
(28, '24B1004', 'keyce'),
(27, '24B1003', '24B1003'),
(26, '24B1002', 'keyce'),
(25, '24B1001', '24B1001'),
(49, '24B3006', '24B3006'),
(50, '25B1001', '25B1001'),
(51, '25B1002', '25B1002');

-- --------------------------------------------------------

--
-- Structure de la table `tp_b1`
--

DROP TABLE IF EXISTS `tp_b1`;
CREATE TABLE IF NOT EXISTS `tp_b1` (
  `id` int NOT NULL AUTO_INCREMENT,
  `matricule_etudiant` varchar(45) DEFAULT NULL,
  `nom` varchar(45) DEFAULT NULL,
  `prenom` varchar(45) DEFAULT NULL,
  `SQL` float DEFAULT NULL,
  `PYTHON` float DEFAULT NULL,
  `UI DESIGN` float DEFAULT NULL,
  `NEUROINFORMATIQUE` float DEFAULT NULL,
  `GGGG` float DEFAULT NULL,
  `ARMES` float DEFAULT NULL,
  `QUATUM` float DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `tp_b1`
--

INSERT INTO `tp_b1` (`id`, `matricule_etudiant`, `nom`, `prenom`, `SQL`, `PYTHON`, `UI DESIGN`, `NEUROINFORMATIQUE`, `GGGG`, `ARMES`, `QUATUM`) VALUES
(1, '24B1010', 'Ken', 'Sudō ', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(2, '24B1007', 'Yōsuke', 'Hirata', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(3, '24B1003', ' Suzune', 'Horikita', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(4, '24B1004', 'Kikyō', 'Kushida', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(5, '24B1009', 'Rokusuke', 'Kōenji', NULL, NULL, 20, NULL, NULL, NULL, NULL),
(6, '24B1008', 'Honami', ' Ichinose', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(7, '24B1005', 'Kei', ' Karuizawa', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(8, '24B1006', 'Airi ', 'Sakura', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(9, '24B1001', 'Kiyotaka', 'Kiyotaka Ayanokōji', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(10, '24B1002', 'Arisu', 'Sakayanagi', NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(11, '25B1001', 'Uranium', 'fghjklm', NULL, NULL, NULL, NULL, NULL, NULL, NULL);

-- --------------------------------------------------------

--
-- Structure de la table `tp_b2`
--

DROP TABLE IF EXISTS `tp_b2`;
CREATE TABLE IF NOT EXISTS `tp_b2` (
  `id` int NOT NULL AUTO_INCREMENT,
  `matricule_etudiant` varchar(45) DEFAULT NULL,
  `nom` varchar(45) DEFAULT NULL,
  `prenom` varchar(45) DEFAULT NULL,
  `STRUCTURES DE DONNéES ET ALGORITHMES` float DEFAULT NULL,
  `DEEPLEARNING` float DEFAULT NULL,
  `ORACLE` float DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `tp_b2`
--

INSERT INTO `tp_b2` (`id`, `matricule_etudiant`, `nom`, `prenom`, `STRUCTURES DE DONNéES ET ALGORITHMES`, `DEEPLEARNING`, `ORACLE`) VALUES
(1, '24B2001', 'Ram', 'Remington', NULL, NULL, NULL),
(2, '24B2002', 'Rem', 'Remington', NULL, NULL, NULL),
(3, '24B2003', 'Emilia', 'Silvershine', NULL, NULL, NULL),
(4, '24B2004', 'Natsuki', 'Subaru', NULL, NULL, NULL),
(5, '24B2005', 'Felt', 'Renwick', NULL, NULL, NULL),
(6, '24B2006', 'Crusch', 'Karsten', NULL, NULL, NULL),
(7, '24B2007', 'Reinhard', 'Van Astrea', NULL, NULL, NULL);

-- --------------------------------------------------------

--
-- Structure de la table `tp_b3`
--

DROP TABLE IF EXISTS `tp_b3`;
CREATE TABLE IF NOT EXISTS `tp_b3` (
  `id` int NOT NULL AUTO_INCREMENT,
  `matricule_etudiant` varchar(45) DEFAULT NULL,
  `nom` varchar(45) DEFAULT NULL,
  `prenom` varchar(45) DEFAULT NULL,
  `ANALYSE ET VISUALISATION DE DONNéES` float DEFAULT NULL,
  `DéTECTION D’ANOMALIES ET SéCURITé NATIONALE` float DEFAULT NULL,
  `ÉTHIQUE ET IA RESPONSABLE` float DEFAULT NULL,
  `PROGRAMMATION ORIENTéE OBJET` float DEFAULT NULL,
  `TECHNOPOLITIQUE` float DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `tp_b3`
--

INSERT INTO `tp_b3` (`id`, `matricule_etudiant`, `nom`, `prenom`, `ANALYSE ET VISUALISATION DE DONNéES`, `DéTECTION D’ANOMALIES ET SéCURITé NATIONALE`, `ÉTHIQUE ET IA RESPONSABLE`, `PROGRAMMATION ORIENTéE OBJET`, `TECHNOPOLITIQUE`) VALUES
(1, '24B3001', ' Kanao', 'Tsuyuri', 16, 19, 20, 18, 20),
(2, '24B3002', 'Inosuke', 'Hashibira', 12, 20, 19.5, 15, 16),
(3, '24B3003', 'Zenitsu', 'Agatsuma', NULL, NULL, NULL, NULL, NULL),
(4, '24B3004', ' Kamado', 'Tanjiro', NULL, NULL, NULL, NULL, NULL),
(5, '24B3005', ' Nezuko', ' Kamado', NULL, NULL, NULL, NULL, NULL);

-- --------------------------------------------------------

--
-- Structure de la table `versement`
--

DROP TABLE IF EXISTS `versement`;
CREATE TABLE IF NOT EXISTS `versement` (
  `id` int NOT NULL AUTO_INCREMENT,
  `numero_facture` varchar(45) DEFAULT NULL,
  `montant_verse` varchar(45) DEFAULT NULL,
  `reste_pension` varchar(45) DEFAULT NULL,
  `matricule_etudiant` varchar(45) DEFAULT NULL,
  `date_versement` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=MyISAM AUTO_INCREMENT=23 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Déchargement des données de la table `versement`
--

INSERT INTO `versement` (`id`, `numero_facture`, `montant_verse`, `reste_pension`, `matricule_etudiant`, `date_versement`) VALUES
(22, '2412V0005', '150000', '850000', '25B1001', '2025-01-21 11:41:49'),
(21, '2412V0004', '200000', '1800000', '24B2006', '2025-01-04 09:51:24'),
(20, '2412V0003', '250000', '750000', '24B1007', '2024-12-23 05:45:55'),
(19, '2412V0002', '500000', '500000', '24B1003', '2024-12-21 10:13:58'),
(18, '2412V0001', '1000000', '0', '24B1002', '2024-12-21 10:11:23');
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
