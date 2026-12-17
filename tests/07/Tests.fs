module Tests
open Xunit
open RecipeStarter

[<Fact>]
let ``parseQuantity accepts positive decimal`` () =
    match Recipe.parseQuantity "2.5" with
    | Ok value -> Assert.True(abs (value - 2.5) < 0.0001,
        "[TEST] Attendu : 2.5 dans Ok. Observé : valeur différente. Prochaine piste : vérifier parseQuantity.")
    | Error message -> Assert.True(false,
        $"[TEST] Attendu : Ok 2.5. Observé : Error {message}. Prochaine piste : vérifier la conversion puis validateQuantity.")

[<Fact>]
let ``parseQuantity rejects text`` () =
    match Recipe.parseQuantity "bad" with
    | Error _ -> ()
    | Ok _ -> Assert.True(false,
        "[TEST] Attendu : une erreur pour bad. Observé : Ok. Prochaine piste : vérifier TODO 2.")

[<Fact>]
let ``validateQuantity rejects zero`` () =
    match Recipe.validateQuantity 0.0 with
    | Error _ -> ()
    | Ok _ -> Assert.True(false,
        "[TEST] Attendu : une erreur pour 0. Observé : Ok. Prochaine piste : vérifier la condition TODO 1.")

[<Fact>]
let ``validateQuantity rejects negative`` () =
    match Recipe.validateQuantity -1.0 with
    | Error _ -> ()
    | Ok _ -> Assert.True(false,
        "[TEST] Attendu : une erreur pour -1. Observé : Ok. Prochaine piste : vérifier strictement positif.")
