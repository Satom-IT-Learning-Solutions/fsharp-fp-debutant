# Exercice 3 - Nommer les données d’un ingrédient

**Jalon :** `ex-03` | **Durée indicative :** 2 h | **Guidage :** guidé

## 1. Objectifs et prérequis
- Vous saurez définir un enregistrement et créer une copie avec `with`.
- Prérequis : rappels sur les fonctions de l’exercice 2.

## 2. La notion en bref
Un **enregistrement** regroupe des données sous des noms fixes. F# ne modifie pas directement l’original : `with` crée une copie où seulement un champ change. Dans le fil rouge, `Ingredient` garde `Name` et `Quantity`.
```fsharp
type Portion = { Count: int; Label: string }
let newPortion = { Count = 4; Label = "personnes" }
let larger = { newPortion with Count = 6 }
```
- **Vocabulaire :** enregistrement = valeur nommée qui regroupe plusieurs données.
- **Pour aller plus loin :** [Enregistrements F#](https://learn.microsoft.com/dotnet/fsharp/language-reference/records/)
- Exemple réduit : type `Ingredient` dans `starters/03/Library.fs`.

## 3. Prédire (Predict)
> Quelle quantité contient `changed` et quelle quantité reste dans `original` ?
```fsharp
let original = { Name = "Farine"; Quantity = 100.0 }
let changed = Recipe.setQuantity 250.0 original
changed.Quantity
original.Quantity
```

## 4. Exécuter et observer (Run)
1. Lancez `dotnet test tests/03/Tests.fsproj -p:CourseTargetProject=../../starters/03/Starter.fsproj`.
2. Comparez les deux quantités avec votre prédiction.

## 5. Investiguer (Investigate)
- Quel champ doit rester égal à celui de l’ingrédient initial ?
- Le starter utilise-t-il `with` ou remplace-t-il toute la valeur ?

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :** complétez `setQuantity` pour retourner une copie avec la nouvelle quantité.
- **Création autonome :** créez `setName` qui retourne une copie avec un nouveau nom sans modifier l’original.

<!-- satom-git:rappel v1 -->
- 💡 **Enregistrez votre travail et posez le jalon :**

  ```bash
  git add .
  git commit -m "ex-03: <ce que vous avez fait>"
  git push origin main
  git tag ex-03
  git push origin ex-03
  ```

  Résultat dans l'onglet **Actions** de votre copie GitHub. En cas de message d'erreur, consultez « Problèmes fréquents » dans le [README](../README.md).

## 7. Point de contrôle
- **Critères de réussite observables :** la quantité change dans la copie, le nom reste intact, l’original reste à 100.0.
- **Vérification automatique :** `dotnet test tests/03/Tests.fsproj -p:CourseTargetProject=../../starters/03/Starter.fsproj`, puis tag `ex-03`.
- **Indices progressifs :**
  <details><summary>Indice 1</summary>Ajoutez la quantité comme argument à setQuantity, puis construisez une copie.</details>
  <details><summary>Indice 2</summary>La syntaxe attendue ressemble à `{ ingredient with Quantity = quantity }` ; vérifiez si elle est déjà écrite en partie.</details>

## 8. Défi facultatif et questions de réflexion
- **Défi (optionnel) :** créez une fonction qui multiplie la quantité sans modifier l’ingrédient original.
- **Questions de transfert :** pourquoi conserver l’original peut-il éviter une erreur dans un pipeline ?

## 9. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j’ai retenu :** ...
- **Blocage rencontré / besoin d’aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
