-- MariaDB dump 10.19  Distrib 10.4.32-MariaDB, for Win64 (AMD64)
--
-- Host: localhost    Database: citoyens
-- ------------------------------------------------------
-- Server version	10.4.32-MariaDB

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `administrateur`
--

DROP TABLE IF EXISTS `administrateur`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `administrateur` (
  `Id` int(11) NOT NULL,
  PRIMARY KEY (`Id`),
  CONSTRAINT `administrateur_ibfk_1` FOREIGN KEY (`Id`) REFERENCES `utilisateur` (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `administrateur`
--

LOCK TABLES `administrateur` WRITE;
/*!40000 ALTER TABLE `administrateur` DISABLE KEYS */;
/*!40000 ALTER TABLE `administrateur` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `asso_6`
--

DROP TABLE IF EXISTS `asso_6`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `asso_6` (
  `Id_jeu` int(11) NOT NULL,
  `Id_evenement` int(11) NOT NULL,
  PRIMARY KEY (`Id_jeu`,`Id_evenement`),
  KEY `Id_evenement` (`Id_evenement`),
  CONSTRAINT `asso_6_ibfk_1` FOREIGN KEY (`Id_jeu`) REFERENCES `jeu` (`Id_jeu`),
  CONSTRAINT `asso_6_ibfk_2` FOREIGN KEY (`Id_evenement`) REFERENCES `evenement` (`Id_evenement`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `asso_6`
--

LOCK TABLES `asso_6` WRITE;
/*!40000 ALTER TABLE `asso_6` DISABLE KEYS */;
/*!40000 ALTER TABLE `asso_6` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `equipe`
--

DROP TABLE IF EXISTS `equipe`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `equipe` (
  `Id_equipe` int(11) NOT NULL AUTO_INCREMENT,
  `nom_equipe` varchar(50) NOT NULL,
  `url_image_equipe` varchar(50) NOT NULL,
  `point_equipe` int(11) DEFAULT NULL,
  `Joueurs_equipe` varchar(50) DEFAULT NULL,
  PRIMARY KEY (`Id_equipe`),
  UNIQUE KEY `nom_equipe` (`nom_equipe`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `equipe`
--

LOCK TABLES `equipe` WRITE;
/*!40000 ALTER TABLE `equipe` DISABLE KEYS */;
INSERT INTO `equipe` VALUES (1,'Team A','https://blabla.com',0,'Dark');
/*!40000 ALTER TABLE `equipe` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `evenement`
--

DROP TABLE IF EXISTS `evenement`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `evenement` (
  `Id_evenement` int(11) NOT NULL AUTO_INCREMENT,
  `libelle` varchar(50) DEFAULT NULL,
  `evenement_point_jeu` int(11) DEFAULT NULL,
  PRIMARY KEY (`Id_evenement`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `evenement`
--

LOCK TABLES `evenement` WRITE;
/*!40000 ALTER TABLE `evenement` DISABLE KEYS */;
/*!40000 ALTER TABLE `evenement` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `jeu`
--

DROP TABLE IF EXISTS `jeu`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `jeu` (
  `Id_jeu` int(11) NOT NULL AUTO_INCREMENT,
  `titre_jeu` varchar(50) NOT NULL,
  `url_image_jeu` varchar(255) NOT NULL,
  PRIMARY KEY (`Id_jeu`),
  UNIQUE KEY `titre_jeu` (`titre_jeu`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `jeu`
--

LOCK TABLES `jeu` WRITE;
/*!40000 ALTER TABLE `jeu` DISABLE KEYS */;
/*!40000 ALTER TABLE `jeu` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `joueurs`
--

DROP TABLE IF EXISTS `joueurs`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `joueurs` (
  `Id_joueurs` int(11) NOT NULL AUTO_INCREMENT,
  `equipe` varchar(50) DEFAULT NULL,
  `pseudo` varchar(50) NOT NULL,
  `url_avatar` varchar(255) DEFAULT NULL,
  `Id_equipe` int(11) NOT NULL,
  `Id` int(11) NOT NULL,
  PRIMARY KEY (`Id_joueurs`),
  UNIQUE KEY `Id` (`Id`),
  UNIQUE KEY `pseudo` (`pseudo`),
  KEY `Id_equipe` (`Id_equipe`),
  CONSTRAINT `joueurs_ibfk_1` FOREIGN KEY (`Id_equipe`) REFERENCES `equipe` (`Id_equipe`),
  CONSTRAINT `joueurs_ibfk_2` FOREIGN KEY (`Id`) REFERENCES `utilisateur` (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `joueurs`
--

LOCK TABLES `joueurs` WRITE;
/*!40000 ALTER TABLE `joueurs` DISABLE KEYS */;
INSERT INTO `joueurs` VALUES (1,'Team A','Dark','http://bla.cdsc.com',1,1);
/*!40000 ALTER TABLE `joueurs` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `matchs`
--

DROP TABLE IF EXISTS `matchs`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `matchs` (
  `Id_match` int(11) NOT NULL AUTO_INCREMENT,
  `round_match` varchar(50) DEFAULT NULL,
  `Match_equipe` varchar(50) DEFAULT NULL,
  `numero_match` int(11) DEFAULT NULL,
  `Id_round` int(11) NOT NULL,
  PRIMARY KEY (`Id_match`),
  UNIQUE KEY `numero_match` (`numero_match`),
  KEY `Id_round` (`Id_round`),
  CONSTRAINT `matchs_ibfk_1` FOREIGN KEY (`Id_round`) REFERENCES `round` (`Id_round`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `matchs`
--

LOCK TABLES `matchs` WRITE;
/*!40000 ALTER TABLE `matchs` DISABLE KEYS */;
/*!40000 ALTER TABLE `matchs` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `participer`
--

DROP TABLE IF EXISTS `participer`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `participer` (
  `Id_equipe` int(11) NOT NULL,
  `Id_match` int(11) NOT NULL,
  `score` int(11) DEFAULT NULL,
  PRIMARY KEY (`Id_equipe`,`Id_match`),
  KEY `Id_match` (`Id_match`),
  CONSTRAINT `participer_ibfk_1` FOREIGN KEY (`Id_equipe`) REFERENCES `equipe` (`Id_equipe`),
  CONSTRAINT `participer_ibfk_2` FOREIGN KEY (`Id_match`) REFERENCES `matchs` (`Id_match`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `participer`
--

LOCK TABLES `participer` WRITE;
/*!40000 ALTER TABLE `participer` DISABLE KEYS */;
/*!40000 ALTER TABLE `participer` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `refreshtoken`
--

DROP TABLE IF EXISTS `refreshtoken`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `refreshtoken` (
  `Id_RefreshToken` int(11) NOT NULL AUTO_INCREMENT,
  `TokenHash` varchar(256) NOT NULL,
  `CreatedAt` datetime DEFAULT NULL,
  `ExpiresAt` datetime DEFAULT NULL,
  `RevokedAt` datetime DEFAULT NULL,
  `ReplacedByTokenHash` varchar(256) DEFAULT NULL,
  `Id` int(11) NOT NULL,
  PRIMARY KEY (`Id_RefreshToken`),
  UNIQUE KEY `TokenHash` (`TokenHash`),
  KEY `Id_Utilisateur` (`Id`),
  CONSTRAINT `RefreshToken_ibfk_1` FOREIGN KEY (`Id`) REFERENCES `utilisateur` (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `refreshtoken`
--

LOCK TABLES `refreshtoken` WRITE;
/*!40000 ALTER TABLE `refreshtoken` DISABLE KEYS */;
INSERT INTO `refreshtoken` VALUES (1,'qNclFapFmSLtmGaWHdoJs1k/1iXX6fR41RL9FElE6Yw=','2026-10-07 12:53:11','2026-10-14 12:53:11','2026-10-07 12:53:16',NULL,1);
/*!40000 ALTER TABLE `refreshtoken` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `round`
--

DROP TABLE IF EXISTS `round`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `round` (
  `Id_round` int(11) NOT NULL AUTO_INCREMENT,
  `numero_round` int(11) DEFAULT NULL,
  `round_tournoi` varchar(50) DEFAULT NULL,
  `Id_tournoi` int(11) NOT NULL,
  PRIMARY KEY (`Id_round`),
  KEY `Id_tournoi` (`Id_tournoi`),
  CONSTRAINT `round_ibfk_1` FOREIGN KEY (`Id_tournoi`) REFERENCES `tournoi` (`Id_tournoi`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `round`
--

LOCK TABLES `round` WRITE;
/*!40000 ALTER TABLE `round` DISABLE KEYS */;
/*!40000 ALTER TABLE `round` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tournoi`
--

DROP TABLE IF EXISTS `tournoi`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `tournoi` (
  `Id_tournoi` int(11) NOT NULL AUTO_INCREMENT,
  `nom_tournoi` varchar(50) NOT NULL,
  `status_tournoi` tinyint(1) DEFAULT NULL,
  `date_debut` date NOT NULL,
  `date_fin` date NOT NULL,
  `Jeu_tournoi` varchar(50) NOT NULL,
  `Id_jeu` int(11) NOT NULL,
  PRIMARY KEY (`Id_tournoi`),
  KEY `Id_jeu` (`Id_jeu`),
  CONSTRAINT `tournoi_ibfk_1` FOREIGN KEY (`Id_jeu`) REFERENCES `jeu` (`Id_jeu`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tournoi`
--

LOCK TABLES `tournoi` WRITE;
/*!40000 ALTER TABLE `tournoi` DISABLE KEYS */;
/*!40000 ALTER TABLE `tournoi` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `utilisateur`
--

DROP TABLE IF EXISTS `utilisateur`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `utilisateur` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `Login` varchar(50) NOT NULL,
  `Pwd` varchar(256) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Login` (`Login`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `utilisateur`
--

LOCK TABLES `utilisateur` WRITE;
/*!40000 ALTER TABLE `utilisateur` DISABLE KEYS */;
INSERT INTO `utilisateur` VALUES (1,'test','arhtXv8YKnYNo+6vrme18ILd4IXrXKIKM2/n7bBB6iFrAFQ+K3pYg4uDg3DmEhjm7SbJ4lHWYkYg0wb4lEhvkg=='),(3,'jean','HFYEIrxbnxxhpyjAY9bzhl2h9pYui3VpxMS2qrk55TbSAnosCAjDse8h+F5JiLFb6HyUoVhPRGlSOuStxOXqDQ==');
/*!40000 ALTER TABLE `utilisateur` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-10-07 14:54:36
