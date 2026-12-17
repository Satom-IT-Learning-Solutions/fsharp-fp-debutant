namespace RecipeStarter

type Ingredient = { Name: string; Quantity: float }
type Step = Chopped of string | Heated of string * int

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

    // TODO 1 : additionnez les durées avec List.sumBy.
    let totalMinutes (steps: Step list) : int =
        0

    // TODO 2 : transformez chaque étape en son nom avec List.map.
    let namesOnly (steps: Step list) : string list =
        []
