# Exercice 5 - Trouver une étape ou signaler son absence

**Jalon :** `ex-05` | **Durée indicative :** 2 h | **Guidage :** guidé

## 1. Objectifs et prérequis
- Vous saurez rechercher dans une liste et représenter l’absence avec `Option`.
- Prérequis : rappel sur les unions de l’exercice 4.

## 2. La notion en bref
Une **option** contient `Some valeur` ou `None`. Elle évite une donnée manquante cachée. Ici, `findStep` recherche un nom et retourne ses minutes ou aucune durée.
```fsharp
let findName name names =
    names |> List.tryFind (fun item -> item = name)
```
- **Vocabulaire :** option = valeur avec `Some` ou `None`.
- **Pour aller plus loin :** [Option F#](https://learn.microsoft.com/dotnet/fsharp/language-reference/options/)
- Exemple réduit : `findStep` dans `starters/05/Library.fs`.

## 3. Prédire (Predict)
> Quelle valeur retourne chaque appel ?
```fsharp
Recipe.findStep "Four" [ Chopped "Oignon"; Heated ("Four", 20) ]
Recipe.findStep "Four" []
```

## 4. Exécuter et observer (Run)
1. Lancez `dotnet test tests/05/Tests.fsproj -p:CourseTargetProject=../../starters/05/Starter.fsproj`.
2. Comparez `Some 20` et `None` avec votre prédiction.

## 5. Investiguer (Investigate)
- Quel mot clé cherche le premier élément correspondant ?
- Pourquoi la liste vide ne doit pas retourner une erreur Python/JavaScript de « valeur indéfinie » ?

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :** complétez `findStep` pour trouver une étape puis convertir sa durée.
- **Création autonome :** créez `hasStep name steps : bool` qui indique seulement si une correspondance existe.

<!-- satom-git:rappel v1 -->
- 💡 **Enregistrez votre travail et posez le jalon :**

  ```bash
  git add .
  git commit -m "ex-05: <ce que vous avez fait>"
  git push origin main
  git tag ex-05
  git push origin ex-05
  ```

  Résultat dans l'onglet **Actions** de votre copie GitHub. En cas de message d'erreur, consultez « Problèmes fréquents » dans le [README](../README.md).

## 7. Point de contrôle
- **Critères de réussite observables :** correspondance exacte renvoie `Some minutes`, absence renvoie `None`, liste vide renvoie `None`.
- **Vérification automatique :** commande ci-dessus puis tag `ex-05`.
- **Indices progressifs :**
  <details><summary>Indice 1</summary>Commencez par chercher dans la liste avec List.tryFind.</details>
  <details><summary>Indice 2</summary>Option.map applique stepMinutes seulement lorsque le résultat est Some.</details>

## 8. Défi facultatif et questions de réflexion
- **Défi (optionnel) :** recherchez sans tenir compte de la casse.
- **Questions de transfert :** quelle différence pratique existe entre `None` et une chaîne vide ?

## 9. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j’ai retenu :** ...
- **Blocage rencontré / besoin d’aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
