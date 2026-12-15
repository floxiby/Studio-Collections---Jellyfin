# Changelog / Historique des versions

## 1.0.4 (2026-12-16)

- FR : Carrousel des studios avec flèches de navigation alignées à droite du titre, à la manière de Jellyfin. Barre horizontale masquée, défilement tactile conservé.
- EN: Studio carousel with Jellyfin-style arrows aligned to the section heading, hidden scrollbar and retained touch scrolling.


## 1.0.3 (2026-12-15)

- FR : Corrige l'affichage intempestif sur les onglets Jellyfin Enhanced (jeTab). Supprime la section sur les autres pages et la restaure une seule fois au retour à l'accueil. Sept tests fonctionnels validés sur le serveur.
- EN: Prevent cards on Jellyfin Enhanced tabs (jeTab), remove stale home sections on navigation and restore a single row on return. Seven functional checks passed on the target server.


## 1.0.2 (2026-12-15)

- FR : Corrige la recherche des presets dans le dossier Server même si le DataPath de Jellyfin est dans `data`. Ajoute un endpoint de diagnostic réservé aux administrateurs.
- EN: Support preset lookup in the Jellyfin Server root when DataPath is a nested `data` directory. Add admin-only preset diagnostics.

## 1.0.1 (2026-12-15)

- FR : Prise en charge des logos/vidéos prédéfinis externes via presets à côté de la DLL ou dans le DataPath persistant, sans recompilation. Anciens presets embarqués conservés en secours.
- EN: Optional external preset logos/videos from the plugin DLL folder or persistent DataPath, with embedded-resource fallback.

## 1.0.0 (2026-12-15)

- Public GitHub source distribution and documentation. / Publication du code source et de la documentation sur GitHub.
- Maintainer set to **floxiby** in the project and plugin metadata. / Développeur indiqué : **floxiby**.
- Jellyfin catalog manifest and packaging procedure prepared. / Préparation du manifeste et de la procédure de publication.
- Third-party preset images/videos no longer downloaded automatically for every build. / Téléchargement automatique des médias tiers désactivé par défaut.
- Functional behavior preserved from 0.9.0; release build and Jellyfin runtime still to validate. / Fonctionnalités 0.9.0 conservées, compilation et exécution 1.0.0 à valider.

## 0.9.0
- FR : Métadonnées enrichies, mainteneur Le Dragon, documentation bilingue et miniature 16:9 centrée. Aucun changement fonctionnel.
- EN: Expanded metadata, maintainer Le Dragon, bilingual documentation and centered 16:9 thumbnail. No functional changes.

## 0.8.0
- FR : Correction du chemin de miniature, masquage optionnel des groupes vides selon les permissions.
- EN: Thumbnail path fix and optional permission-aware empty-group filtering.

## 0.7.0
- FR : Compteurs, ordre aléatoire, chargement différé et revue statique de sécurité.
- EN: Counts, random ordering, lazy loading and static security review.

## 0.6.2
- FR : Administration à quatre onglets, listes défilantes, StudioIds copiables, diagnostic lisible ; suppression de la section Du même studio et du cache disque associé.
- EN: Four-tab administration, scrollable lists, copyable studio IDs, readable diagnostics; removed related-studio section and associated disk cache.

## 0.6.0
- FR : Sauvegarde ZIP, diagnostic, cache des correspondances et délai de survol vidéo.
- EN: ZIP backup, diagnostics, group matching cache and hover delay.

## 0.5.2
- FR : Icônes de réorganisation et de repli, titre personnalisé de la liste native.
- EN: Reorder and collapse icons, custom native list title.

## 0.5.1
- FR : Groupes repliables, navigation native multi-studios et avertissements de doublons.
- EN: Collapsible groups, native multi-studio navigation and duplicate warnings.

## 0.5.0
- FR : Glisser-déposer, import/export JSON, paramètres d'accueil et de vidéo.
- EN: Drag and drop, JSON import/export, home and video settings.

## 0.4.x
- FR : Médias prédéfinis, locaux et externes, couleurs, prévisualisation et correctifs d'import.
- EN: Preset, local and external media, colors, previews and upload fixes.

## 0.3.0
- FR : Administration native et intégration automatique JavaScript Injector.
- EN: Native administration and automatic JavaScript Injector integration.

## 0.1–0.2
- FR : Premières versions autonomes des groupes de studios.
- EN: Initial standalone studio group versions.