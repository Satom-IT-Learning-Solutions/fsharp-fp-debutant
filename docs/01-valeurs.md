# Exercice 1 - Calculer avec des valeurs

**Jalon :** `ex-01` | **Durée indicative :** 1 h 30 | **Guidage :** très guidé

## 1. Objectifs et prérequis
- Vous saurez associer un nom à une valeur avec `let` et lire une expression.
- Prérequis : ouvrir un terminal, créer une variable dans un autre langage et lancer une commande .NET.

## 2. La notion en bref
Une **expression** produit une valeur ; une **valeur liée** associe cette valeur à un nom dans une fonction F#. F# déduit souvent le type sans annotation. Dans la recette, `let addMinutes 45 15` doit produire `60`.
```fsharp
let tasses = 2
let total = tasses * 3
```
- **Vocabulaire :** expression = morceau de code qui produit une valeur ; valeur liée = nom associé à une valeur avec `let`.
- **Pour aller plus loin :** [Valeurs F#](https://learn.microsoft.com/dotnet/fsharp/language-reference/values/)
- Exemple commenté : `starters/01/Library.fs`, module `Recipe`.

## 3. Prédire (Predict)
> Avant d’exécuter le code ci-dessous, notez ce que vous pensez qu’il va afficher ou produire, puis pourquoi.
```fsharp
Recipe.addMinutes 45 15
```

## 4. Exécuter et observer (Run)
1. Depuis la racine, lancez `dotnet test tests/01/Tests.fsproj`. Le test doit montrer `[TEST]` puis `TODO non complété : addMinutes` si l’index reste sur le starter.
2. Comparez la sortie observée avec votre prédiction.

## 5. Investiguer (Investigate)
- Ouvrez `starters/01/Library.fs` : quel paramètre représente la durée initiale ?
- Quel symbole doit connecter `minutes` et `extra` pour obtenir leur somme ?

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :** dans `Library.fs`, complétez **TODO 1** : `addMinutes` doit retourner la somme des deux paramètres entiers.
- **Création autonome :** ajoutez une fonction `remainingMinutes (cooking: int) (elapsed: int) : int` qui produit la durée restante. Testez manuellement `remainingMinutes 30 12 = 18`.

<!-- satom-git:rappel v1 -->
- 💡 **Enregistrez votre travail et posez le jalon :**

  ```bash
  git add .
  git commit -m "ex-01: <ce que vous avez fait>"
  git push origin main
  git tag ex-01
  git push origin ex-01
  ```

  Résultat dans l'onglet **Actions** de votre copie GitHub. En cas de message d'erreur, consultez « Problèmes fréquents » dans le [README](../README.md).

## 7. Point de contrôle
- **Critères de réussite observables :** `45 + 15` donne `60`, zéro est conservé, une valeur négative est acceptée dans le test.
- **Vérification automatique :** `dotnet test tests/01/Tests.fsproj` puis push du tag `ex-01`.
- **Indices progressifs :**
  <details><summary>Indice 1</summary>Commencez par lire les trois paramètres et le nom de la fonction dans le fichier Library.fs.</details>
  <details><summary>Indice 2</summary>FS0010 ou une valeur -1 indiquent que le corps de la fonction n’est pas encore remplacé.</details>

## 8. Défi facultatif et questions de réflexion
- **Défi (optionnel) :** créez une fonction qui refuse mentalement une somme négative sans modifier encore les tests.
- **Questions de transfert :** quelle différence voyez-vous entre une expression qui retourne une valeur et une instruction qui écrit à l’écran ?

## 9. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j’ai retenu :** ...
- **Blocage rencontré / besoin d’aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
