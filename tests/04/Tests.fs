module Tests
open Xunit
open RecipeStarter

[<Fact>]
let ``stepMinutes reads heated minutes`` () =
    Assert.True(Recipe.stepMinutes (Heated ("Four", 20)) = 20,
        "[TEST] Attendu : Heated(\"Four\", 20) retourne 20. Observé : valeur différente. Prochaine piste : lire la branche Heated.")

[<Fact>]
let ``stepMinutes handles chopped step`` () =
    Assert.True(Recipe.stepMinutes (Chopped "Oignon") = 0,
        "[TEST] Attendu : Chopped ne contient pas de minuteur. Observé : valeur différente. Prochaine piste : lire la branche Chopped.")

[<Fact>]
let ``stepMinutes handles zero minutes`` () =
    Assert.True(Recipe.stepMinutes (Heated ("Four", 0)) = 0,
        "[TEST] Attendu : 0 minute reste 0. Observé : valeur différente. Prochaine piste : vérifier la valeur extraite.")
