module Tests
open Xunit
open RecipeStarter

[<Fact>]
let ``addMinutes sums regular values`` () =
    Assert.True(Recipe.addMinutes 45 15 = 60,
        "[TEST] Attendu : 45 + 15 = 60. Observé : valeur incorrecte. Prochaine piste : vérifier TODO 1 dans starters/01/Library.fs.")

[<Fact>]
let ``addMinutes handles zero`` () =
    Assert.True(Recipe.addMinutes 20 0 = 20,
        "[TEST] Attendu : ajouter zéro conserve la durée. Observé : valeur incorrecte. Prochaine piste : vérifier l’opération dans addMinutes.")

[<Fact>]
let ``addMinutes handles negative extra`` () =
    Assert.True(Recipe.addMinutes 30 -5 = 25,
        "[TEST] Attendu : une durée additionnée de -5 vaut 25. Observé : valeur incorrecte. Prochaine piste : vérifier les paramètres et l’opérateur.")
