# F# — programmation fonctionnelle débutant

Apprendre les principes de la programmation fonctionnelle en F# en construisant progressivement un petit catalogue de recettes. Le fil rouge couvre les durées, les ingrédients, les étapes, les listes, les erreurs et la préparation finale.

## À la fin du parcours, vous pourrez
- exprimer des calculs avec des valeurs liées et des fonctions ;
- représenter des données avec des enregistrements et des unions discriminées ;
- traiter des absences avec `Option` et des erreurs avec `Result` ;
- transformer des collections avec des fonctions d’ordre supérieur ;
- organiser un pipeline F# testable et lisible.

## Public, prérequis, durée et environnement

Public : débutants ayant déjà pratiqué au moins un autre langage. Prérequis : variables, conditions, boucles, fonctions et terminal. Durée indicative : **18 h**, installation et auto-diagnostic compris.

Environnement de référence : SDK .NET 10, F#, xUnit, VS Code ou Visual Studio, sur Windows, macOS ou Linux.

## Avant de commencer

1. Faites [l’auto-diagnostic](docs/auto-diagnostic.md).
2. Suivez la section « Git et GitHub » de [docs/00-installation.md](docs/00-installation.md).
3. Copiez le cours :

<!-- satom-git:copie v1 -->
### Copier le cours dans votre compte GitHub

Ce dépôt est un **modèle** : vous travaillez dans **votre propre copie**, jamais dans le dépôt du cours.

1. En haut de la page de ce dépôt, cliquez sur **Use this template**, puis **Create a new repository**.
2. Remplissez le formulaire :
   - **Owner :** votre compte ;
   - **Repository name :** `fsharp-fp-debutant` ;
   - **Visibilité :** **Private**, sauf consigne contraire de votre enseignant.
3. Cliquez sur **Create repository**. Vous arrivez sur votre copie : `https://github.com/<votre-identifiant>/fsharp-fp-debutant`.
4. Dans un terminal, placez-vous dans le dossier où vous rangez vos cours, puis récupérez votre copie :

   ```bash
   gh repo clone <votre-identifiant>/fsharp-fp-debutant
   cd fsharp-fp-debutant
   ```

   **Toutes les commandes du cours se lancent depuis ce dossier** (la racine du dépôt).
5. Vérifiez que votre dossier est bien relié à votre copie :

   ```bash
   git remote -v
   ```

   Les deux lignes affichées doivent contenir `github.com/<votre-identifiant>/fsharp-fp-debutant`. Si elles contiennent `Satom-IT-Learning-Solutions`, vous avez récupéré le dépôt du cours au lieu de votre copie : supprimez ce dossier et recommencez à l’étape 1.
6. *Si votre enseignant le demande*, donnez-lui accès à votre copie : **Settings** → **Collaborators** → **Add people**, puis saisissez son identifiant GitHub.

4. Terminez l’installation des outils F# et lancez le premier test :

```bash
dotnet test tests/01/Tests.fsproj
```

Au début, les tests de comportement doivent échouer : cette sortie est normale tant que les TODO ne sont pas corrigés.

## Travailler avec Git et GitHub

<!-- satom-git:travail v1 -->
### Enregistrer son travail

Un **commit** est une photo de votre code à un instant donné, accompagnée d'un message qui dit ce qui a changé. Un **push** envoie vos commits sur GitHub. Faites un commit dès qu'une étape fonctionne, et un push au moins à la fin de chaque séance.

```bash
git status
git add .
git commit -m "ex-01: <ce que vous avez fait>"
git push origin main
```

| Commande | Ce qu'elle fait |
|---|---|
| `git status` | Liste les fichiers modifiés depuis le dernier commit. |
| `git add .` | Ajoute toutes ces modifications au prochain commit. |
| `git commit -m "…"` | Crée le commit avec votre message. |
| `git push origin main` | Envoie vos commits sur votre copie GitHub. |

- Dans le message, remplacez `01` par le numéro de l'exercice en cours et décrivez la modification en quelques mots, par exemple `ex-02: ajouter le constructeur`.
- Avant `git add .`, lisez la liste affichée par `git status` : aucun mot de passe, fichier personnel ou dossier de compilation ne doit y apparaître.
- Pour revoir vos derniers commits : `git log --oneline -5`.

<!-- satom-git:jalon v1 -->
### Poser un jalon

Un **jalon** est une étiquette Git (un *tag*) nommée `ex-01`, `ex-02`… que vous posez sur votre dernier commit pour dire « j'ai terminé cet exercice ». Quand vous envoyez cette étiquette sur GitHub, les tests de l'exercice se lancent automatiquement.

À la fin de chaque exercice, depuis la racine du dépôt (exemple pour l'exercice 01) :

```bash
git status
git push origin main
git tag ex-01
git push origin ex-01
```

| Commande | Ce qu'elle fait |
|---|---|
| `git status` | Doit afficher `nothing to commit, working tree clean`. Sinon, faites d'abord un commit (voir « Enregistrer son travail »). |
| `git push origin main` | Envoie votre code sur GitHub, s'il ne l'est pas déjà. |
| `git tag ex-01` | Pose l'étiquette `ex-01` sur votre dernier commit. |
| `git push origin ex-01` | Envoie l'étiquette sur GitHub : la vérification démarre. |

Pour voir vos étiquettes et le commit sur lequel chacune est posée :

```bash
git tag
git log --oneline --decorate -5
```

L'étiquette apparaît entre parenthèses à côté du commit, par exemple `(tag: ex-01)`.

Vous pouvez reposer une étiquette autant de fois que nécessaire (voir « Problèmes fréquents ») : seule la dernière vérification compte.

<!-- satom-git:resultat v1 -->
### Lire le résultat de la vérification

1. Sur la page de votre copie GitHub, ouvrez l’onglet **Actions**.
2. Repérez la ligne **Vérification ex-01** (avec le numéro de votre exercice). Un rond jaune signifie que la vérification est en cours : attendez quelques minutes.
3. Lisez le résultat :
   - ✅ **coche verte** : les tests de l’exercice passent. Vous pouvez passer à l’exercice suivant.
   - ❌ **croix rouge** : au moins un test échoue. Cliquez sur la ligne, puis sur l’étape marquée en rouge, et cherchez les lignes qui commencent par `[TEST]`. Elles indiquent ce qui était attendu, ce qui a été observé et une piste à vérifier.
4. Après une croix rouge : corrigez votre code, relancez les tests sur votre ordinateur avec la commande indiquée dans l’exercice, faites un commit, puis reposez l’étiquette (voir « Problèmes fréquents »).

Un push sans étiquette lance seulement une vérification de compilation, nommée **Vérification main** : une coche verte sur celle-ci ne signifie pas que l’exercice est réussi.

<!-- satom-git:problemes v1 -->
### Problèmes fréquents

| Message ou situation | Que faire |
|---|---|
| `fatal: not a git repository` | Vous n’êtes pas dans le dossier du cours. Placez-vous dedans avec `cd`, puis recommencez. |
| `Author identity unknown` ou `Please tell me who you are` | Faites l’étape « Vous présenter à Git » du guide d’installation. |
| `Authentication failed`, `Permission denied`, ou le terminal demande un mot de passe | Lancez `gh auth login` (voir le guide d’installation), puis `gh auth setup-git`, et recommencez. |
| `nothing to commit, working tree clean` au moment du commit | Il n’y a rien de nouveau à enregistrer. Vérifiez que vos fichiers sont bien sauvegardés dans l’éditeur. |
| `src refspec main does not match any` | Aucun commit n’existe encore. Faites un commit, puis recommencez le push. |
| `! [rejected] main -> main (fetch first)` | Votre copie GitHub contient un commit que vous n’avez pas (par exemple une modification faite sur le site). Lancez `git pull --no-rebase --no-edit origin main`, puis `git push origin main`. N’utilisez **jamais** `--force`. |
| `CONFLICT` après `git pull` | Ouvrez chaque fichier indiqué, gardez la bonne version entre les marqueurs `<<<<<<<`, `=======` et `>>>>>>>`, supprimez les marqueurs, puis lancez `git add .`, `git commit -m "ex-01: résoudre le conflit"` et `git push origin main`. En cas de doute, demandez de l’aide avant de continuer. |
| `tag 'ex-01' already exists`, étiquette posée sur le mauvais commit, ou exercice corrigé après une croix rouge | Reposez l’étiquette sur votre dernier commit avec les commandes ci-dessous. |
| L’étiquette est envoyée mais pas le code | Lancez `git push origin main`, puis reposez l’étiquette avec les commandes ci-dessous. |
| Aucune vérification n’apparaît dans l’onglet **Actions** | Vérifiez que l’étiquette a été envoyée (`git push origin ex-01`) et que vous regardez **votre copie**, pas le dépôt du cours. |

**Reposer une étiquette** (exemple pour l’exercice 01) :

```bash
git tag -d ex-01
git push origin --delete ex-01
git tag ex-01
git push origin ex-01
```

| Commande | Ce qu’elle fait |
|---|---|
| `git tag -d ex-01` | Supprime l’étiquette sur votre ordinateur. |
| `git push origin --delete ex-01` | Supprime l’étiquette sur GitHub. Si GitHub répond qu’elle n’existe pas, continuez. |
| `git tag ex-01` | Pose l’étiquette sur votre dernier commit. |
| `git push origin ex-01` | Envoie l’étiquette : une nouvelle vérification démarre. |

## Parcours

| Étape | Sujet | Jalon | Durée indicative |
|---|---|---|---|
| 01 | [Expressions et valeurs](docs/01-valeurs.md) | ex-01 | 1 h 30 |
| 02 | [Fonctions et tuples](docs/02-fonctions.md) | ex-02 | 2 h |
| 03 | [Enregistrements](docs/03-enregistrements.md) | ex-03 | 2 h |
| 04 | [Unions discriminées](docs/04-unions.md) | ex-04 | 2 h |
| 05 | [Option](docs/05-option.md) | ex-05 | 2 h |
| 06 | [Collections immuables](docs/06-collections.md) | ex-06 | 2 h |
| 07 | [Result et validation](docs/07-result.md) | ex-07 | 2 h |
| 08 | [Piping et composition](docs/08-pipeline.md) | ex-08 | 2 h |
| 09 | [Projet final](docs/09-projet-final.md) | ex-09 | 2 h 30 |

## Glossaire

- **Application curriée** : manière dont une fonction F# reçoit ses paramètres un par un ; voir [Exercice 2](docs/02-fonctions.md).
- **Composition** : combinaison de petites fonctions pour produire une transformation plus grande ; voir [Exercice 8](docs/08-pipeline.md).
- **Enregistrement** : valeur nommée qui regroupe plusieurs données ; voir [Exercice 3](docs/03-enregistrements.md).
- **Expression** : morceau de code qui produit une valeur ; voir [Exercice 1](docs/01-valeurs.md).
- **Fold** : opération qui combine les éléments d’une collection pour produire une seule valeur ; voir [Exercice 6](docs/06-collections.md).
- **Map** : transformation qui applique une fonction à chaque élément d’une liste ; voir [Exercice 6](docs/06-collections.md).
- **Motif** : forme décrivant les cas possibles que l’on veut reconnaître ; voir [Exercice 4](docs/04-unions.md).
- **Option** : valeur qui représente soit une donnée, soit l’absence de donnée ; voir [Exercice 5](docs/05-option.md).
- **Pipeline** : enchaînement de transformations où chaque résultat devient l’entrée suivante ; voir [Exercice 8](docs/08-pipeline.md).
- **Result** : valeur qui représente soit un succès, soit une erreur descriptive ; voir [Exercice 7](docs/07-result.md).
- **Tuples** : regroupement ordonné de plusieurs valeurs ; voir [Exercice 2](docs/02-fonctions.md).
- **Union discriminée** : type qui représente plusieurs variantes possibles connues ; voir [Exercice 4](docs/04-unions.md).
- **Valeur liée** : nom associé à une valeur avec `let` ; voir [Exercice 1](docs/01-valeurs.md).

## Lire un message d’erreur

Dans `Library.fs(12,5): error FS0010: Unexpected symbol`, regardez d’abord le fichier, puis sa ligne. La description après `error` indique le problème. Corrigez la **première** erreur affichée avant les suivantes. Cherchez aussi le mot `TODO` dans les lignes de test.

## Règles de travail & usage transparent de l’IA

Ne commitez ni mots de passe, ni clés API, ni données personnelles. Vous pouvez demander à une IA d’expliquer une erreur ou une documentation, mais pas de générer aveuglément une solution. Chaque billet de sortie déclarera l’aide utilisée. La compréhension sera vérifiée par explication, débogage ou modification surprise, jamais par un détecteur IA ni par le volume de commits.

## Ressources
- [Documentation F# officielle](https://learn.microsoft.com/dotnet/fsharp/)
- [Guide des collections F#](https://learn.microsoft.com/dotnet/fsharp/language-reference/fsharp-collection-types)
