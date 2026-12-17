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

    // TODO 1 : utilisez pattern matching pour lire les deux variantes.
    let stepMinutes (step: Step) : int =
        0
