module Tests
open Xunit
open RecipeStarter

[<Fact>]
let ``scaleIngredients scales a normal value`` () =
    Assert.True(abs (Recipe.scaleIngredients 2.0 3.5 - 7.0) < 0.0001,
        "[TEST] Attendu : 2.0 × 3.5 = 7.0. Observé : valeur différente. Prochaine piste : vérifier TODO 1.")

[<Fact>]
let ``scaleIngredients leaves one factor unchanged`` () =
    Assert.True(abs (Recipe.scaleIngredients 1.0 4.0 - 4.0) < 0.0001,
        "[TEST] Attendu : le facteur 1 conserve la quantité. Observé : valeur différente. Prochaine piste : vérifier scaleIngredients.")

[<Fact>]
let ``formatDuration formats integer minutes`` () =
    Assert.True(Recipe.formatDuration 45 = "45 min",
        "[TEST] Attendu : \"45 min\". Observé : chaîne différente. Prochaine piste : vérifier TODO 2 dans formatDuration.")
