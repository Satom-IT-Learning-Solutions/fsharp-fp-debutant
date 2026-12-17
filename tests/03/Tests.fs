module Tests
open Xunit
open RecipeStarter

[<Fact>]
let ``setQuantity changes quantity`` () =
    let original = { Name = "Farine"; Quantity = 100.0 }
    let changed = Recipe.setQuantity 250.0 original
    Assert.True(changed.Quantity = 250.0,
        "[TEST] Attendu : la copie contient 250.0. Observé : quantité différente. Prochaine piste : vérifier TODO 1.")

[<Fact>]
let ``setQuantity preserves name`` () =
    let original = { Name = "Farine"; Quantity = 100.0 }
    let changed = Recipe.setQuantity 250.0 original
    Assert.True(changed.Name = "Farine",
        "[TEST] Attendu : le nom reste Farine. Observé : nom changé ou perdu. Prochaine piste : vérifier avec mise à jour de copie.")

[<Fact>]
let ``setQuantity keeps original unchanged`` () =
    let original = { Name = "Farine"; Quantity = 100.0 }
    let _ = Recipe.setQuantity 250.0 original
    Assert.True(original.Quantity = 100.0,
        "[TEST] Attendu : l’enregistrement original reste à 100.0. Observé : il a été modifié. Prochaine piste : ne pas remplacer l’objet original.")
