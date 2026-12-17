# Exercice 7 - Valider les données avec Result

**Jalon :** `ex-07` | **Durée indicative :** 2 h | **Guidage :** guidé

## 1. Objectifs et prérequis
- Vous saurez convertir du texte en nombre et représenter une erreur avec `Result`.
- Prérequis : rappel sur `Option` et les listes des exercices 5 et 6.

## 2. La notion en bref
`Result<'Success,'Error>` contient `Ok valeur` ou `Error message`. Il indique à la fois qu’une opération a réussi ou échoué et pourquoi. Ici, une quantité doit être positive.
```fsharp
let positive value =
    if value > 0.0 then Ok value
    else Error "quantité invalide"
```
- **Vocabulaire :** Result = valeur représentant succès ou erreur descriptive.
- **Pour aller plus loin :** [Gérer les erreurs F#](https://learn.microsoft.com/dotnet/fsharp/language-reference/results/)
- Exemple réduit : `validateQuantity` dans `starters/07/Library.fs`.

## 3. Prédire (Predict)
> Quelle valeur représente chaque résultat ?
```fsharp
Recipe.parseQuantity "2.5"
Recipe.parseQuantity "bad"
```

## 4. Exécuter et observer (Run)
1. Lancez `dotnet test tests/07/Tests.fsproj -p:CourseTargetProject=../../starters/07/Starter.fsproj`.
2. Comparez `Ok 2.5` et `Error ...` avec votre prédiction.

## 5. Investiguer (Investigate)
- Quel type de valeur `Double.TryParse` retourne-t-il ?
- Où la validation positive doit-elle être appelée ?

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :** complétez `validateQuantity` puis `parseQuantity`.
- **Création autonome :** créez `validateName name : Result<string,string>` qui refuse une chaîne vide.

<!-- satom-git:rappel v1 -->
- 💡 **Enregistrez votre travail et posez le jalon :**

  ```bash
  git add .
  git commit -m "ex-07: <ce que vous avez fait>"
  git push origin main
  git tag ex-07
  git push origin ex-07
  ```

  Résultat dans l'onglet **Actions** de votre copie GitHub. En cas de message d'erreur, consultez « Problèmes fréquents » dans le [README](../README.md).

## 7. Point de contrôle
- **Critères de réussite observables :** texte positif produit `Ok`, texte invalide produit `Error`, zéro et négatif produisent `Error`.
- **Vérification automatique :** commande ci-dessus puis tag `ex-07`.
- **Indices progressifs :**
  <details><summary>Indice 1</summary>Une quantité positive respecte quantity > 0.0.</details>
  <details><summary>Indice 2</summary>Double.TryParse renvoie true et une valeur pour "2.5", false et zéro pour "bad". Regardez son motif dans parseQuantity.</details>

## 8. Défi facultatif et questions de réflexion
- **Défi (optionnel) :** créez un message distinct pour une chaîne vide.
- **Questions de transfert :** quelle différence existe entre `Option` et `Result` lorsqu’une opération échoue ?

## 9. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j’ai retenu :** ...
- **Blocage rencontré / besoin d’aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
