# Exercice 2 - Transmettre des données aux fonctions

**Jalon :** `ex-02` | **Durée indicative :** 2 h | **Guidage :** très guidé

## 1. Objectifs et prérequis
- Vous saurez déclarer une fonction à plusieurs paramètres et manipuler un tuple.
- Prérequis : Exercice 1 ; rappel express : quelle valeur donne `addMinutes 45 15` ?

## 2. La notion en bref
Une fonction peut recevoir plusieurs valeurs séparées par des espaces. En F#, cela s’appelle **application curriée** : elle reçoit les paramètres un par un. Un **tuple** regroupe plusieurs valeurs dans un ordre fixe, par exemple `(2, "portions")`.
```fsharp
let doubleValue value = value * 2
let pair = (3, "four")
```
- **Vocabulaire :** tuple = groupe ordonné de valeurs ; application curriée = réception successive des paramètres.
- **Pour aller plus loin :** [Fonctions en F#](https://learn.microsoft.com/dotnet/fsharp/language-reference/functions/)
- Exemple réduit : `scaleIngredients` dans `starters/02/Library.fs`.

## 3. Prédire (Predict)
> Notez avant l’exécution ce que produit l’appel ci-dessous.
```fsharp
Recipe.scaleIngredients 2.0 3.5
```

## 4. Exécuter et observer (Run)
1. Lancez `dotnet test tests/02/Tests.fsproj -p:CourseTargetProject=../../starters/02/Starter.fsproj`.
2. Comparez les tests rouges avec votre prédiction.

## 5. Investiguer (Investigate)
- Dans `Library.fs`, quel paramètre représente le facteur ?
- Pourquoi `-1.0` est-il une valeur temporaire différente d’une fonction corrigée ?

## 6. Modifier puis créer (Modify & Make)
- **Modification guidée :** complétez les deux TODO : multiplier les quantités puis construire une chaîne `"<minutes> min"`.
- **Création autonome :** créez une fonction `formatQuantity (quantity: float) : string` qui retourne la quantité suivie de `g`.

<!-- satom-git:rappel v1 -->
- 💡 **Enregistrez votre travail et posez le jalon :**

  ```bash
  git add .
  git commit -m "ex-02: <ce que vous avez fait>"
  git push origin main
  git tag ex-02
  git push origin ex-02
  ```

  Résultat dans l'onglet **Actions** de votre copie GitHub. En cas de message d'erreur, consultez « Problèmes fréquents » dans le [README](../README.md).

## 7. Point de contrôle
- **Critères de réussite observables :** facteur 2 sur 3.5 donne 7.0 ; facteur 1 conserve la quantité ; 45 devient `"45 min"`.
- **Vérification automatique :** commande ci-dessus puis tag `ex-02`.
- **Indices progressifs :**
  <details><summary>Indice 1</summary>Vérifiez que les types sont bien des nombres à virgule flottante.</details>
  <details><summary>Indice 2</summary>Pour une chaîne, F# fournit `sprintf "%d min" minutes` ; regardez la ligne formatDuration.</details>

## 8. Défi facultatif et questions de réflexion
- **Défi (optionnel) :** combinez `scaleIngredients` et `formatDuration` pour afficher une quantité et une durée.
- **Questions de transfert :** pourquoi un tuple convient-il mieux qu’une chaîne pour transporter plusieurs données typées ?

## 9. Billet de sortie (à compléter avant de passer à la suite)
- **Ce que j’ai retenu :** ...
- **Blocage rencontré / besoin d’aide :** (ou « Aucun »)
- **Aide utilisée (IA, pair, doc) :** déclaration transparente en 1 ligne.
- **Prochaine action :** ...
