# Exercice 4 - Représenter les types d’étapes

**Jalon :** `ex-04` | **Durée indicative :** 2 h | **Guidage :** guidé

## 1. Objectifs et prérequis
- Vous saurez définir une union discriminée et lire ses variantes avec le filtrage par motif.
- Prérequis : rappel sur les enregistrements de l’exercice 3.

## 2. La notion en bref
Une **union discriminée** décrit toutes les formes possibles d’une donnée. Une **variante** porte un nom ; le **motif** indique quoi faire pour chaque variante.
```fsharp
type Status = Ready | Waiting of int
let waitStatus status =
    match status with
    | Ready -> 0
    | Waiting minutes -> minutes
```
- **Vocabulaire :** union discriminée = type avec plusieurs variantes connues ; motif = forme qui décrit une variante.
- **Pour aller plus loin :** [Motifs F#](https://learn.microsoft.com/dotnet/fsharp/language-reference/pattern-matching/)
- Exemple réduit : `Step` dans `starters/04/Library.fs`.

## 3. Prédire (Predict)
> Que produisent ces deux appels ?
```fsharp
Recipe.stepMinutes (Chopped "Oignon")
Recipe.stepMinutes (Heated ("Four", 20))
```

## 4. Exécuter et observer (Run)
1. Lancez `dotnet test tests/04/Tests.fsproj -p:CourseTargetProject=../../starters/04/Starter.fsproj`.
2. Comparez `0` et `20` avec votre prédiction.

## 5. Investiguer (Investigate)
- Quelle ligne ignore le nom de `Chopped` ?
- Quelle valeur représente les minutes dans `Heated` ?

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :** complétez `stepMinutes` pour lire les deux variantes avec `match`.
- **Création autonome :** ajoutez `stepName` qui retourne le nom contenu dans `Chopped` ou `Heated`.

<!-- satom-git:rappel v1 -->
- 💡 **Enregistrez votre travail et posez le jalon :**

  ```bash
  git add .
  git commit -m "ex-04: <ce que vous avez fait>"
  git push origin main
  git tag ex-04
  git push origin ex-04
  ```

  Résultat dans l'onglet **Actions** de votre copie GitHub. En cas de message d'erreur, consultez « Problèmes fréquents » dans le [README](../README.md).

## 7. Point de contrôle
- **Critères de réussite observables :** `Chopped` vaut 0, `Heated` retourne ses minutes, `0 minute` reste valide.
- **Vérification automatique :** commande ci-dessus puis tag `ex-04`.
- **Indices progressifs :**
  <details><summary>Indice 1</summary>Chaque variante doit apparaître dans une branche séparée du match.</details>
  <details><summary>Indice 2</summary>Dans Heated (name, minutes), seule la valeur minutes doit être retournée ; utilisez underscores pour ignorer name.</details>

## 8. Défi facultatif et questions de réflexion
- **Défi (optionnel) :** ajoutez une variante `Rested of string * int` déjà dans vos notions actuelles.
- **Questions de transfert :** que se passerait-il si une nouvelle variante était oubliée ?

## 9. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j’ai retenu :** ...
- **Blocage rencontré / besoin d’aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
