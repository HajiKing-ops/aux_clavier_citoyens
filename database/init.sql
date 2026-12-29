-- Schéma MariaDB sans données. L’ordre respecte les clés étrangères.

CREATE TABLE `utilisateur` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `email` varchar(200) NOT NULL,
  `Pwd` varchar(256) NOT NULL,
  `role` varchar(50) NOT NULL,
  `nom` varchar(60) DEFAULT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `email` (`email`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE `jeu` (
  `Id_jeu` varchar(36) NOT NULL,
  `titre_jeu` varchar(50) NOT NULL,
  `url_image_jeu` varchar(255) NOT NULL,
  PRIMARY KEY (`Id_jeu`),
  UNIQUE KEY `titre_jeu` (`titre_jeu`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE `joueurs` (
  `Id_joueurs` int(11) NOT NULL AUTO_INCREMENT,
  `pseudo` varchar(50) NOT NULL,
  `url_avatar` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`Id_joueurs`),
  UNIQUE KEY `pseudo` (`pseudo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE `evenement` (
  `Id_evenement` int(11) NOT NULL AUTO_INCREMENT,
  `libelle` varchar(50) DEFAULT NULL,
  PRIMARY KEY (`Id_evenement`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE `tournoi` (
  `Id_tournoi` varchar(36) NOT NULL,
  `nom_tournoi` varchar(50) NOT NULL,
  `status_tournoi` tinyint(1) DEFAULT NULL,
  `date_debut` datetime DEFAULT NULL,
  `date_fin` datetime DEFAULT NULL,
  `Id_jeu` varchar(36) NOT NULL,
  `nombre_equipes_max` int(11) NOT NULL DEFAULT 2,
  PRIMARY KEY (`Id_tournoi`),
  KEY `Id_jeu` (`Id_jeu`),
  CONSTRAINT `tournoi_ibfk_1` FOREIGN KEY (`Id_jeu`) REFERENCES `jeu` (`Id_jeu`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE `round` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `numero_round` int(11) NOT NULL,
  `Id_tournoi` varchar(36) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `Id_tournoi` (`Id_tournoi`,`numero_round`),
  CONSTRAINT `round_ibfk_1` FOREIGN KEY (`Id_tournoi`) REFERENCES `tournoi` (`Id_tournoi`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE `equipe` (
  `Id_equipe` varchar(36) NOT NULL,
  `nom_equipe` varchar(50) NOT NULL,
  `url_image_equipe` varchar(256) NOT NULL,
  `point_equipe` int(11) DEFAULT NULL,
  `Id_tournoi` varchar(36) NOT NULL,
  PRIMARY KEY (`Id_equipe`),
  UNIQUE KEY `Id_tournoi` (`Id_tournoi`,`nom_equipe`),
  CONSTRAINT `equipe_ibfk_1` FOREIGN KEY (`Id_tournoi`) REFERENCES `tournoi` (`Id_tournoi`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE `matchs` (
  `Id_match` int(11) NOT NULL AUTO_INCREMENT,
  `numero_match` int(11) NOT NULL,
  `id` int(11) NOT NULL,
  PRIMARY KEY (`Id_match`),
  UNIQUE KEY `id` (`id`,`numero_match`),
  CONSTRAINT `matchs_ibfk_1` FOREIGN KEY (`id`) REFERENCES `round` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE `l_appartenance` (
  `Id_joueurs` int(11) NOT NULL,
  `Id_equipe` varchar(36) NOT NULL,
  PRIMARY KEY (`Id_joueurs`,`Id_equipe`),
  KEY `Id_equipe` (`Id_equipe`),
  CONSTRAINT `l_appartenance_ibfk_1` FOREIGN KEY (`Id_joueurs`) REFERENCES `joueurs` (`Id_joueurs`),
  CONSTRAINT `l_appartenance_ibfk_2` FOREIGN KEY (`Id_equipe`) REFERENCES `equipe` (`Id_equipe`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE `participer` (
  `Id_equipe` varchar(36) NOT NULL,
  `Id_match` int(11) NOT NULL,
  `score` int(11) DEFAULT NULL,
  PRIMARY KEY (`Id_equipe`,`Id_match`),
  KEY `Id_match` (`Id_match`),
  CONSTRAINT `participer_ibfk_1` FOREIGN KEY (`Id_equipe`) REFERENCES `equipe` (`Id_equipe`),
  CONSTRAINT `participer_ibfk_2` FOREIGN KEY (`Id_match`) REFERENCES `matchs` (`Id_match`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE `proposer` (
  `Id_jeu` varchar(36) NOT NULL,
  `Id_evenement` int(11) NOT NULL,
  `point_jeu` int(11) DEFAULT NULL,
  PRIMARY KEY (`Id_jeu`,`Id_evenement`),
  KEY `Id_evenement` (`Id_evenement`),
  CONSTRAINT `proposer_ibfk_1` FOREIGN KEY (`Id_jeu`) REFERENCES `jeu` (`Id_jeu`),
  CONSTRAINT `proposer_ibfk_2` FOREIGN KEY (`Id_evenement`) REFERENCES `evenement` (`Id_evenement`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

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
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
