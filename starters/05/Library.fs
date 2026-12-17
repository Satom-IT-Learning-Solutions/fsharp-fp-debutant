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

    // TODO 1 : trouvez une étape dont le nom contient name.
    let findStep (name: string) (steps: Step list) : int option =
        None
