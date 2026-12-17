# Exercice 8 - Composer un pipeline de recette

**Jalon :** `ex-08` | **Durée indicative :** 2 h | **Guidage :** autonome

## 1. Objectifs et prérequis
- Vous saurez enchaîner des transformations avec `|>` et composer une petite fonction.
- Prérequis : rappels sur les listes, `Option` et `Result` des exercices 5 à 7.

## 2. La notion en bref
Un **pipeline** passe le résultat précédent à la fonction suivante avec `|>`. Une **composition** lie des fonctions dans un enchaînement logique. Dans ce cours, nous vérifions ensuite transformons les étapes en noms.
```fsharp
let trim text = text.Trim()
let prepare = trim
let result = "  soupe " |> prepare
```
- **Vocabulaire :** pipeline = enchaînement de transformations ; composition = combinaison de fonctions petites.
- **Pour aller plus loin :** [Piping F#](https://learn.microsoft.com/dotnet/fsharp/language-reference/functions/#pipelines)
- Exemple autonome : aucune correction de `prepareRecipe` n’est donnée dans ce starter.

## 3. Prédire (Predict)
> Quel résultat produit une recette correcte et une recette sans étapes ?
```fsharp
Recipe.prepareRecipe { Name = "Soupe"; Ingredients = []; Steps = [ Chopped "Légumes"; Heated ("Cuisson", 20) ] }
Recipe.prepareRecipe { Name = "Soupe"; Ingredients = []; Steps = [] }
```

## 4. Exécuter et observer (Run)
1. Lancez `dotnet test tests/08/Tests.fsproj -p:CourseTargetProject=../../starters/08/Starter.fsproj`.
2. Comparez les deux résultats avec votre prédiction.

## 5. Investiguer (Investigate)
- Dans quelle branche prépare-t-on une liste de noms ?
- Quelle validation doit arrêter la fonction avec `Error` ?

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :** complétez `prepareRecipe` pour valider le nom, les étapes, puis produire `namesOnly`.
- **Création autonome :** ajoutez une fonction `buildSummary recipe : Result<string,string>` qui combine le nom, le nombre d’ingrédients et le total des minutes.

<!-- satom-git:rappel v1 -->
- 💡 **Enregistrez votre travail et posez le jalon :**

  ```bash
  git add .
  git commit -m "ex-08: <ce que vous avez fait>"
  git push origin main
  git tag ex-08
  git push origin ex-08
  ```

  Résultat dans l'onglet **Actions** de votre copie GitHub. En cas de message d'erreur, consultez « Problèmes fréquents » dans le [README](../README.md).

## 7. Point de contrôle
- **Critères de réussite observables :** recette valide retourne les noms dans l’ordre ; nom vide retourne `Error` ; liste d’étapes vide retourne `Error`.
- **Vérification automatique :** commande ci-dessus puis tag `ex-08`.
- **Indices progressifs :**
  <details><summary>Indice 1</summary>Commencez par vérifier les contraintes avec if puis match les cas.</details>
  <details><summary>Indice 2</summary>Après les validations, utilisez namesOnly recipe.Steps pour construire Ok.</details>

## 8. Défi facultatif et questions de réflexion
- **Défi (optionnel) :** utilisez `|>` pour éviter les variables intermédiaires.
- **Questions de transfert :** expliquez où la logique doit s’arrêter si une recette contient une étape invalide.

## 9. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j’ai retenu :** ...
- **Blocage rencontré / besoin d’aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
