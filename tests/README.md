# Tests des exercices

Toutes les commandes se lancent depuis la racine du dépôt.

```bash
dotnet test tests/01/Tests.fsproj
dotnet test tests/02/Tests.fsproj -p:CourseTargetProject=../../starters/02/Starter.fsproj
dotnet test tests/03/Tests.fsproj -p:CourseTargetProject=../../starters/03/Starter.fsproj
dotnet test tests/04/Tests.fsproj -p:CourseTargetProject=../../starters/04/Starter.fsproj
dotnet test tests/05/Tests.fsproj -p:CourseTargetProject=../../starters/05/Starter.fsproj
dotnet test tests/06/Tests.fsproj -p:CourseTargetProject=../../starters/06/Starter.fsproj
dotnet test tests/07/Tests.fsproj -p:CourseTargetProject=../../starters/07/Starter.fsproj
dotnet test tests/08/Tests.fsproj -p:CourseTargetProject=../../starters/08/Starter.fsproj
```

Les tests utilisent les mêmes commandes sur Windows, macOS et Linux. Pour vérifier un dossier de solution temporaire :

```bash
dotnet test tests/08/Tests.fsproj -p:CourseTargetProject=/chemin/absolu/Starter.fsproj
```
