module Tests
open Xunit
open RecipeStarter

[<Fact>]
let ``prepareRecipe accepts valid recipe`` () =
    let recipe =
        { Name = "Soupe"; Ingredients = [ { Name = "Eau"; Quantity = 1.0 } ]; Steps = [ Chopped "Légumes"; Heated ("Cuisson", 20) ] }
    match Recipe.prepareRecipe recipe with
    | Ok names ->
        if names <> [ "Légumes"; "Cuisson" ] then
            Assert.Fail("[TEST] Attendu : liste ordonnée des étapes. Observé : liste différente. Prochaine piste : vérifier TODO 1.")
    | Error message ->
        Assert.Fail($"[TEST] Attendu : recette valide acceptée. Observé : Error {message}. Prochaine piste : vérifier les validations de prepareRecipe.")

[<Fact>]
let ``prepareRecipe rejects empty name`` () =
    let recipe = { Name = ""; Ingredients = []; Steps = [ Chopped "Oignon" ] }
    match Recipe.prepareRecipe recipe with
    | Error _ -> ()
    | Ok _ -> Assert.Fail("[TEST] Attendu : une erreur pour un nom vide. Observé : Ok. Prochaine piste : vérifier la validation du nom.")

[<Fact>]
let ``prepareRecipe rejects empty steps`` () =
    let recipe = { Name = "Soupe"; Ingredients = []; Steps = [] }
    match Recipe.prepareRecipe recipe with
    | Error _ -> ()
    | Ok _ -> Assert.Fail("[TEST] Attendu : une erreur pour aucune étape. Observé : Ok. Prochaine piste : vérifier la validation des étapes.")
