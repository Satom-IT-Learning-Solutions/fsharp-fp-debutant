module Tests
open Xunit
open RecipeStarter

[<Fact>]
let ``totalMinutes sums step durations`` () =
    let steps = [ Chopped "Oignon"; Heated ("Four", 20); Heated ("Cuisson", 10) ]
    Assert.True(Recipe.totalMinutes steps = 30,
        "[TEST] Attendu : 20 + 10 = 30. Observé : total différent. Prochaine piste : vérifier TODO 1.")

[<Fact>]
let ``totalMinutes handles empty list`` () =
    Assert.True(Recipe.totalMinutes [] = 0,
        "[TEST] Attendu : une liste vide totalise 0. Observé : total différent. Prochaine piste : vérifier l’addition initiale.")

[<Fact>]
let ``namesOnly transforms all steps`` () =
    let steps = [ Chopped "Oignon"; Heated ("Four", 20) ]
    Assert.True(Recipe.namesOnly steps = [ "Oignon"; "Four" ],
        "[TEST] Attendu : [\"Oignon\"; \"Four\"]. Observé : liste différente. Prochaine piste : vérifier TODO 2.")
