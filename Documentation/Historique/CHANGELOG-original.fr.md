# Changelog

Toutes les modifications notables du dépôt `GSEVS-GalacticShrine-Configuration-Apparence` doivent être documentées dans ce fichier.

Format inspiré de [Keep a Changelog](https://keepachangelog.com/fr/1.1.0/).
Ce projet utilise une logique de versionnement alignée sur les versions d'assembly du projet `.csproj`.

---

## [1.0.0.0] - 2026-07-04

### Résumé

Cette version initialise l’intégration entre `GalacticShrine.Configuration` et `GalacticShrine.Apparence` pour charger des paramètres et templates Apparence depuis `GsC`.

### Dépôt

- Projet `GalacticShrine.Configuration.Apparence` : dépôt `GSEVS-GalacticShrine-Configuration-Apparence`.
- Modèle cible : une DLL = un dépôt GitHub dédié.

### Dépendances projet

- `GalacticShrine.Apparence`
- `GalacticShrine.Configuration`
- `GalacticShrine`

### Ajouté

- Ajout de `ConfigurationApparence`.
- Ajout de `TemplateApparenceGsC`.
- Ajout de la passerelle entre les données `GsC` et les modèles Apparence.

### Notes

- Première entrée de changelog créée à partir de l’état réel de l’archive récente.
- Les changements antérieurs éventuels ne sont pas détaillés dans ce dépôt.
