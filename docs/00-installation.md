<!-- satom-git:installation v1 -->
## Git et GitHub

**Git** enregistre l’historique de votre code sur votre ordinateur. **GitHub** conserve une copie de votre travail en ligne et vérifie automatiquement vos exercices. Ces étapes se font **une seule fois par ordinateur**.

### 1. Créer un compte GitHub

Si vous n’en avez pas encore, créez un compte sur [github.com/signup](https://github.com/signup). Notez votre **identifiant** : il apparaît dans l’adresse de vos dépôts, `https://github.com/<votre-identifiant>`.

### 2. Installer Git et GitHub CLI

- **Windows :** installez [Git for Windows](https://git-scm.com/download/win) en gardant les options par défaut, puis [GitHub CLI](https://cli.github.com/).
- **macOS :** installez [Homebrew](https://brew.sh/) si vous ne l’avez pas, puis lancez `brew install git gh`.
- **Linux :** installez le paquet `git` avec le gestionnaire de paquets de votre distribution, puis GitHub CLI en suivant [les instructions officielles](https://github.com/cli/cli/blob/trunk/docs/install_linux.md).

Fermez le terminal, ouvrez-en un nouveau, puis vérifiez :

```bash
git --version
gh --version
```

Chaque commande doit afficher un numéro de version (par exemple `git version 2.x.x` et `gh version 2.x.x`). Si le terminal répond que la commande est introuvable, fermez-le, rouvrez-le, et vérifiez l’installation.

### 3. Vous présenter à Git

```bash
git config --global user.name "Prénom Nom"
git config --global user.email "votre-adresse@example.com"
git config --global init.defaultBranch main
```

Remplacez le nom et l’adresse par les vôtres. Utilisez l’adresse de votre compte GitHub, ou l’adresse `…@users.noreply.github.com` indiquée dans **Settings → Emails** de GitHub si vous préférez garder votre adresse privée. Ces informations apparaissent dans l’historique de vos commits ; ce ne sont pas des mots de passe.

### 4. Connecter le terminal à GitHub

```bash
gh auth login
```

Répondez aux questions dans cet ordre : `GitHub.com` → `HTTPS` → `Yes` (authentifier Git avec vos identifiants GitHub) → `Login with a web browser`. Copiez le code à 8 caractères affiché, appuyez sur Entrée, collez le code dans la page qui s’ouvre et validez. Vérifiez ensuite :

```bash
gh auth status
```

La réponse doit contenir `Logged in to github.com account <votre-identifiant>`.

**Critère de réussite :** `git --version`, `gh --version` et `gh auth status` fonctionnent sans erreur.

## Installer F# et .NET

- **Windows/macOS/Linux :** installez le SDK [`.NET 10`](https://dotnet.microsoft.com/download/dotnet/10.0).
- Dans VS Code, installez l’extension Ionide F# si vous souhaitez un éditeur avec coloration et complétion.

Vérifiez :

```bash
dotnet --version
dotnet --list-sdks
```

Une ligne commençant par `10.0` doit apparaître dans la sortie.

## Premier lancement

Depuis la racine du dépôt :

```bash
dotnet restore tests/01/Tests.fsproj
dotnet test tests/01/Tests.fsproj
```

Résultat attendu : une compilation réussie puis plusieurs tests rouges affichant `[TEST]`. C’est normal : `starter 01` contient encore les TODO de l’exercice 01.

**Si vous voyez `dotnet : The term ... is not recognized` :** vérifiez que .NET est installé puis rouvrez le terminal.

**Si vous voyez `Library.fs not found` :** utilisez `cd fsharp-fp-debutant` depuis le dossier où vous avez cloné le dépôt.
