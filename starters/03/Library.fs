namespace RecipeStarter

type Ingredient = { Name: string; Quantity: float }

module Recipe =
    let addMinutes (minutes: int) (extra: int) : int =
        minutes + extra

    let scaleIngredients (factor: float) (amount: float) : float =
        factor * amount

    let formatDuration (minutes: int) : string =
        sprintf "%d min" minutes

    // TODO 1 : créez une copie avec une nouvelle quantité.
    let setQuantity (quantity: float) (ingredient: Ingredient) : Ingredient =
        { ingredient with Quantity = 0.0 }
