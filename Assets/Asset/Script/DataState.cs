public enum ProductType
{
    Tempe,
    Tape
}

public enum GameState
{
    Playing,
    Paused,
    DayComplete,
    GameOver
}

public enum StateRack
{
    Locked,
    Available,
    Empty
}
public enum StateSlotRak
{
    Locked,
    Empty,

    Occupied
}

public enum LocationCamera
{
    Dapur,
    Rak,
    Order
}

public enum ProductLocation
{
    InWrapper,
    OnRack,
    InInventory
}

public enum StateProduct
{
    fermenting,
    complete,
    busuk,
}
public enum StateBowl
{
    Kosong,
    Clean,
    // ReadyToSoak,
    Soaking,
    ReadyToCook,
    Cook,
    Dry,
    Waiting,
    Fermentation,
    Mixed
}

public enum StateKukusan
{
    kosong,
    close,
    steaming,
    steamed
}

public enum StateIngredient
{
    raw,
    clean,
    soaked,
    cooked,
    coolingdown,
    readyToMix,
    mixed,
    fermented
}

public enum StateWrapper
{
    kosong,
    berdaun,

    berisibahan,

    wrap


}

public enum StateVisualIngredient
{
    raw,
    rawBowl,
    soaked,
    steamer,
    cookedSteamer,
    cookedBowl,
    coolingdown,
    mixed,
    cetakan,
    fermented
}

public enum ItemType
{
    Kedelai,
    Ragi, 
    singkong,

    Tempe,
    Tape
}
public enum ItemCategory
{
    Ingredient, 
    Product
}

public enum StateTypeRagi
{
    ragiTape,
    ragiTempe
}

public enum StateLocation
{
    Prepare,
    Wastafel,
    Transit,
    Soak,
    RagiMixing,

    WrappingArea,
    Fermentation,
    Drying,
    Kompor,
    KukusanDefault,
    BowlDefault,
    SlotIngredient,
    RagiSlot
}


public enum IngredientType
{
    Kedelai,
    Ragi,
    Singkong
}

public enum RecipeList
{
    Tempe,
    Tape
}