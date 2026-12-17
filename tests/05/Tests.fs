module Tests
open Xunit
open RecipeStarter

[<Fact>]
let ``findStep finds matching heated step`` () =
    let steps = [ Chopped "Oignon"; Heated ("Four", 20) ]
    Assert.True(Recipe.findStep "Four" steps = Some 20,
        "[TEST] Attendu : Four retourne Some 20. Observé : valeur différente. Prochaine piste : vérifier findStep.")

[<Fact>]
let ``findStep returns none when missing`` () =
    Assert.True(Recipe.findStep "Four" [ Chopped "Oignon" ] = None,
        "[TEST] Attendu : aucune correspondance retourne None. Observé : une valeur a été trouvée. Prochaine piste : examiner la comparaison.")

[<Fact>]
let ``findStep handles empty list`` () =
    Assert.True(Recipe.findStep "Four" [] = None,
        "[TEST] Attendu : une liste vide retourne None. Observé : valeur différente. Prochaine piste : gérer la liste vide.")
