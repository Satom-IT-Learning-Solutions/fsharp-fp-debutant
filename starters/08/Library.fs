namespace RecipeStarter

type Ingredient = { Name: string; Quantity: float }
type Step = Chopped of string | Heated of string * int
type Recipe = { Name: string; Ingredients: Ingredient list; Steps: Step list }

module Recipe =
    let addMinutes (minutes: int) (extra: int) : int =
        minutes + extra

    let scaleIngredients (factor: float) (amount: float) : float =
        factor * amount

    let formatDuration (minutes: int) : string =
        sprintf "%d min" minutes

    let setQuantity (quantity: float) (ingredient: Ingredient) : Ingredient =
        { ingredient with Quantity = quantity }

    let stepMinutes (step: Step) : int =
        match step with
        | Chopped _ -> 0
        | Heated (_, minutes) -> minutes

    let findStep (name: string) (steps: Step list) : int option =
        steps
        |> List.tryFind (fun step ->
            match step with
            | Chopped n -> n.Contains(name)
            | Heated (n, _) -> n.Contains(name))
        |> Option.map stepMinutes

    let totalMinutes (steps: Step list) : int =
        steps |> List.sumBy stepMinutes

    let namesOnly (steps: Step list) : string list =
        steps
        |> List.map (fun step ->
            match step with
            | Chopped name -> name
            | Heated (name, _) -> name)

    let validateQuantity (quantity: float) : Result<float, string> =
        if System.Double.IsNaN quantity || quantity <= 0.0 then
            Error "quantity doit être strictement positive"
        else Ok quantity

    let parseQuantity (text: string) : Result<float, string> =
        match System.Double.TryParse(text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture) with
        | true, quantity -> validateQuantity quantity
        | false, _ -> Error "quantité invalide"

    // TODO 1 : vérifiez le nom et les étapes, puis construisez namesOnly.
    let prepareRecipe (recipe: Recipe) : Result<string list, string> =
        Error "TODO non complété : prepareRecipe"
