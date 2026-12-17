# Exercice 9 - Projet final : catalogue fonctionnel

**Jalon :** `ex-09` | **Durée indicative :** 2 h 30 | **Guidage :** autonome

## Cahier des charges

Construisez une petite bibliothèque de catalogue de recettes en intégrant les notions des exercices 1 à 8. Votre dépôt doit contenir :
- un type `Recipe` déjà défini dans le fil rouge ;
- des fonctions pour calculer une durée totale, rechercher une étape, valider une quantité et préparer une recette ;
- une interface console séparée de la logique ;
- des tests xUnit sans saisie utilisateur.

## Compétences exigées

Toute compétence suivante a été pratiquée : enregistrement, union discriminée, `Option`, `Result`, liste immuable, map/fold/filter, pipeline, validation et test automatisé.

## Grille d’évaluation

| Critère | Insuffisant | Acquis | Maîtrisé |
|---|---|---|---|
| Modélisation fonctionnelle | Types ou fonctions confondus | Types utilisés correctement | Variantes pertinentes, copies immuables |
| Fonctionnalité | Quelques fonctions absentes | Toutes les fonctions demandées | Cas limites prévus sans erreur |
| Validation | Entrées invalides acceptées | Noms et quantités validés | Messages stables pour chaque erreur |
| Sécurité | Secrets ou données personnelles | Aucun secret commité | `.gitignore` et entrées sûres vérifiés |
| Explication | Démarche difficile à suivre | Justification claire | Choix expliqués et alternatives comparées |
| Débogage | Correction sans diagnostic | Première erreur identifiée | Cas surprise isolé puis corrigé |

## Vérification

```bash
dotnet test tests/08/Tests.fsproj -p:CourseTargetProject=starters/08/Starter.fsproj
```

Poussez ensuite le tag `ex-09`.
