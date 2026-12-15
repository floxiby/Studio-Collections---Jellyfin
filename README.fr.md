# Studio Collections 1.0.2

**Développeur / mainteneur : [floxiby](https://github.com/floxiby)** · GPL-3.0-only · Jellyfin 12.4 / .NET 10

[English documentation](README.md) | [Historique](CHANGELOG.md) | [Revue de sécurité](SECURITY-REVIEW.md)

Studio Collections ajoute des groupes de studios personnalisés en première position sur l'accueil web Jellyfin. Regroupez plusieurs StudioIds dans une carte, personnalisez logos, couleurs et vidéos au survol, puis accédez à la liste native des films et séries. Les compteurs et le masquage des groupes vides tiennent compte des contenus accessibles à l'utilisateur connecté. L'ordre aléatoire ne modifie pas l'ordre enregistré.

## Installation simplifiée (recommandée)

**Aucune compilation nécessaire.** Installer et activer d'abord le plugin **JavaScript Injector** compatible avec votre version de Jellyfin.

1. Aller dans **Tableau de bord > Extensions > Dépôts > Ajouter**.
2. Ajouter un dépôt nommé `Studio Collections` avec cette URL :

   `https://raw.githubusercontent.com/floxiby/Studio-Collections---Jellyfin/main/manifest.json`

3. Enregistrer, ouvrir le **Catalogue**, sélectionner **Studio Collections**, puis **Installer**.
4. Redémarrer Jellyfin et configurer les groupes dans les paramètres du plugin.

[Version publique à télécharger](https://github.com/floxiby/Studio-Collections---Jellyfin/releases/tag/v1.0.2). Le binaire est compilé automatiquement sans médias de studios tiers.

## Installation manuelle / compilation (Windows)

Installer et activer JavaScript Injector, ainsi que le SDK .NET 10 pour compiler. Décompresser les sources, copier éventuellement un dossier `presets` contenant uniquement des médias que vous avez le droit d’utiliser, puis lancer dans PowerShell :

```powershell
dotnet restore
dotnet build -c Release
```

Arrêter Jellyfin. Sauvegarder l'ancien dossier du plugin **hors** du dossier plugins. Conserver le XML de configuration et le dossier de données `StudioCollectionsMedia`. Copier uniquement `bin/Release/net10.0/Jellyfin.Plugin.StudioCollections.dll`, `meta.json`, `thumb.png` et `icon.png` dans un nouveau dossier `StudioCollections_1.0.2.0` sous le dossier plugins Jellyfin (habituellement `%ProgramData%\Jellyfin\Server\plugins`). Redémarrer puis actualiser le navigateur avec Ctrl+F5. Le chargeur est enregistré automatiquement auprès de JavaScript Injector.


## Presets externes sans compilation (1.0.1)

Après installation via le catalogue, créer un dossier **presets** à côté de la DLL installée, par exemple :

    C:\ProgramData\Jellyfin\Server\plugins\Studio Collections_1.0.2.0\presets\

Placer directement les fichiers de presets dans ce dossier, avec les noms reconnus dans l'administration : par exemple disney.webp, disney.mp4, marvel-studios.webp et marvel-studios.mp4. Logos : WEBP ; vidéos : MP4. Aucun redémarrage ni recompilation nécessaire après copie, mais rafraîchir le navigateur (Ctrl+F5). Le nom réel du dossier de plugin dépend de Jellyfin.

**Emplacement persistant recommandé :** le dossier StudioCollectionsMedia/presets dans le DataPath de Jellyfin, généralement C:\ProgramData\Jellyfin\Server\StudioCollectionsMedia\presets\ sous Windows. Ce chemin dépend de l'installation. Le plugin lit dans cet ordre : presets à côté de la DLL, presets du DataPath, puis ressources embarquées. Le dossier versionné du plugin peut être remplacé lors des mises à jour.

Les médias tiers ne sont pas distribués publiquement. Utiliser uniquement des fichiers autorisés.


**Correction 1.0.2 :** le plugin cherche aussi dans `C:\ProgramData\Jellyfin\Server\StudioCollectionsMedia\presets\` si le `DataPath` est un sous-dossier du répertoire Server. Pour diagnostiquer les fichiers trouvés, ouvrir en tant qu'administrateur `/StudioCollections/admin/preset-diagnostics` sur l'URL de votre serveur. L'endpoint renvoie les dossiers vérifiés, leur existence et les fichiers reconnus.

## Configuration

Tableau de bord > Plugins > Studio Collections > Paramètres. Créer les groupes, sélectionner les studios associés, choisir les médias prédéfinis, locaux, HTTPS ou aucun, et les couleurs. Réordonner par glisser-déposer ou avec les flèches. Enregistrer. Les paramètres généraux contrôlent le titre, les vidéos, les compteurs, l'ordre aléatoire et le masquage des groupes vides. Les compteurs et le filtrage utilisent l'API native et un cache mémoire temporaire par utilisateur. Une erreur API ne masque pas un groupe.

## Sauvegarde et restauration

L'onglet Sauvegarde exporte un JSON ou un ZIP contenant la configuration enregistrée et les médias locaux. Les médias prédéfinis et caches sont exclus. Pour restaurer, sauvegarder les données actuelles, importer `configuration.json` et enregistrer, arrêter Jellyfin, puis copier le contenu de `media/` dans `StudioCollectionsMedia` sous le DataPath de Jellyfin. Redémarrer et vérifier. La restauration ZIP reste manuelle.

## Métadonnées et distribution

La miniature locale `thumb.png` (1280 × 720) est référencée par `imagePath` dans `meta.json`. Le développeur est floxiby. Une installation manuelle peut toujours afficher une description native vide ou un dépôt inconnu : Jellyfin récupère les informations du catalogue depuis un dépôt. Le dépôt GitHub est https://github.com/floxiby/Studio-Collections---Jellyfin. Le [manifeste public Jellyfin](manifest.json) pointe maintenant vers la Release compilée et son checksum MD5 exact. La compilation et la publication sont automatisées avec GitHub Actions. Voir `RELEASING.md`.

## Sécurité et crédits

Voir SECURITY-REVIEW.md pour la revue statique précédente et ses limites. Les URL des médias locaux sont publiques en lecture : ne pas importer de fichiers confidentiels. Code GPL-3.0-only (LICENSE), inspiré de ParticularFlix-JMSFusion (https://github.com/hebolysouza/ParticularFlix-JMSFusion), notamment pour la navigation multi-studios. Les droits de redistribution des médias prédéfinis téléchargés séparément restent à vérifier avant toute publication d'un binaire les intégrant. La compilation et le fonctionnement de la 1.0.0 restent à valider sur le serveur cible. Les médias prédéfinis ne sont pas inclus dans le code source public ni dans les compilations CI propres.

## Code source et médias

Le code est publié sous licence GPL-3.0-only. Les logos et vidéos des studios tiers ne sont pas redistribués par défaut. Pour une compilation personnelle, copier dans `presets/` uniquement les fichiers dont vous avez les droits d’utilisation. Sans ce dossier, le plugin fonctionne avec des logos personnalisés, des médias locaux ou des URL, mais les médias prédéfinis intégrés seront indisponibles.