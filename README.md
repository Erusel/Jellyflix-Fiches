# Jellyflix Fiches

Fiche en fenêtre, aperçu au survol et pastilles qualité. Module de **Jellyflix** pour Jellyfin, chargé par [Jellyflix Core](https://github.com/Erusel/Jellyflix-Core).

- Fiche d'un film / d'une série en fenêtre par-dessus la page : bande-annonce muette, logo, Lecture / Ma liste / J'aime, synopsis, distribution, épisodes par saison, titres similaires
- Aperçu agrandi au survol d'une affiche, avec bande-annonce
- Pastilles qualité sur les pages de détails : 4K, HDR, Dolby Vision, Atmos, codecs, langues audio et sous-titres
- Bouton crayon vers **Jellyflix Studio** (admins) s'il est installé

## Prérequis

- Jellyfin **10.11** ou **12.x**, client web (navigateur, Jellyfin Media Player…)
- [**Jellyflix Core**](https://github.com/Erusel/Jellyflix-Core) : c'est lui qui charge les scripts de ce module
- le [thème CSS Jellyflix](https://github.com/Erusel/Jellyflix) (une ligne dans *Tableau de bord → Général → CSS personnalisé*)

## Installation

1. *Tableau de bord → Extensions → Dépôts* : ajouter le dépôt Jellyflix

   ```
   https://raw.githubusercontent.com/Erusel/Jellyflix-Repository/main/manifest.json
   ```

2. *Catalogue* : installer **Jellyflix Core** et **Jellyflix Fiches**.
3. Redémarrer Jellyfin, puis recharger la page du navigateur (Ctrl + F5).

Installation à la main : prendre le zip de la [dernière release](https://github.com/Erusel/Jellyflix-Fiches/releases/latest) (le fichier en `.11.zip` pour Jellyfin 10.11, en `.12.zip` pour 12.x), le décompresser dans un dossier du répertoire `plugins` du serveur, redémarrer.

## Réglages

Dans le panneau ⚙ (en bas à droite du site), pour chaque utilisateur :

- Aperçu au survol
- Fiche en fenêtre (façon Netflix)
- Bandes-annonces automatiques

## Fichiers

| Fichier | Rôle |
|---|---|
| `src/Web/00-reglages.js` | options du panneau ⚙ |
| `src/Web/10-modal.js` | la fiche en fenêtre (`window.nfOpenModal`, `window.nfCloseModal`, `window.nfPlay`) |
| `src/Web/20-apercu.js` | l'aperçu au survol (`window.nfClosePop`) |
| `src/Web/30-pastilles.js` | les pastilles qualité |

Les scripts de `src/Web/` sont intégrés à la DLL ; Jellyflix Core les assemble avec ceux des autres modules, dans l'ordre alphabétique des fichiers.

## Compiler

```sh
dotnet build src/Jellyflix.Fiches.csproj -p:JellyfinVersion=12.0.0    # Jellyfin 12.x  (net10.0)
dotnet build src/Jellyflix.Fiches.csproj -p:JellyfinVersion=10.11.0   # Jellyfin 10.11 (net9.0)
./scripts/package.sh 1.0.0                                   # les deux zips dans dist/
```

Publier une version : compléter `CHANGELOG.md`, puis `git tag v1.0.1 && git push --tags`. GitHub Actions compile les deux variantes et crée la release ; le catalogue [Jellyflix-Repository](https://github.com/Erusel/Jellyflix-Repository) la reprend automatiquement.

## Licence

MIT
