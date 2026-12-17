# Exercice 6 - Transformer une liste immuable

**Jalon :** `ex-06` | **Durée indicative :** 2 h | **Guidage :** guidé

## 1. Objectifs et prérequis
- Vous saurez calculer un total et transformer les noms d’une liste avec `map`, `filter` et `fold`.
- Prérequis : rappel sur `Option` de l’exercice 5.

## 2. La notion en bref
Une **liste F# immuable** n’est pas modifiée : une opération produit une nouvelle liste. `map` transforme chaque élément, `filter` garde certains éléments, et `fold` combine les éléments dans un accumulateur.
```fsharp
let minutes = [10; 20]
let doubles = minutes |> List.map (fun value -> value * 2)
let total = minutes |> List.fold (+) 0
```
- **Vocabulaire :** map = transformation élément par élément ; fold = combinaison dans un accumulateur.
- **Pour aller plus loin :** [Collections F#](https://learn.microsoft.com/dotnet/fsharp/language-reference/fsharp-collection-types/)
- Exemple réduit : `totalMinutes` dans `starters/06/Library.fs`.

## 3. Prédire (Predict)
> Quel total obtient-on avant d’ajouter une solution ?
```fsharp
Recipe.totalMinutes [ Chopped "Oignon"; Heated ("Four", 20); Heated ("Cuisson", 10) ]
```

## 4. Exécuter et observer (Run)
1. Lancez `dotnet test tests/06/Tests.fsproj -p:CourseTargetProject=../../starters/06/Starter.fsproj`.
2. Comparez `30` avec votre prédiction.

## 5. Investiguer (Investigate)
- Quel type de collection reçoit `totalMinutes` ?
- Pourquoi `[]` est-il une valeur totale valide dans le test ?

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :** complétez `totalMinutes` et `namesOnly`.
- **Création autonome :** créez `heatedOnly` qui garde uniquement les variantes `Heated`.

<!-- satom-git:rappel v1 -->
- 💡 **Enregistrez votre travail et posez le jalon :**

  ```bash
  git add .
  git commit -m "ex-06: <ce que vous avez fait>"
  git push origin main
  git tag ex-06
  git push origin ex-06
  ```

  Résultat dans l'onglet **Actions** de votre copie GitHub. En cas de message d'erreur, consultez « Problèmes fréquents » dans le [README](../README.md).

## 7. Point de contrôle
- **Critères de réussite observables :** total normal 30, liste vide donne 0, noms retournés dans l’ordre.
- **Vérification automatique :** commande ci-dessus puis tag `ex-06`.
- **Indices progressifs :**
  <details><summary>Indice 1</summary>Regardez stepMinutes : elle fournit déjà un entier pour chaque étape.</details>
  <details><summary>Indice 2</summary>List.sumBy transforme et additionne ; List.map transforme chaque élément sans changer la liste originale.</details>

## 8. Défi facultatif et questions de réflexion
- **Défi (optionnel) :** ajoutez un filtre avant le calcul pour ne compter que les étapes `Heated`.
- **Questions de transfert :** quelle différence existe entre une liste immuable et une liste modifiée sur place ?

## 9. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j’ai retenu :** ...
- **Blocage rencontré / besoin d’aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
