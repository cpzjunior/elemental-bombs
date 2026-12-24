namespace ElementalBombs.Core.Arena;

/// <summary>What a cell is made of. Something else (a <see cref="Block"/>) may stand on it.</summary>
public enum Floor
{
    /// <summary>Plain floor.</summary>
    Plain,

    /// <summary>Deep water: nobody walks on it. It conducts, and freezes into <see cref="Ice"/>.</summary>
    Water,

    /// <summary>Frozen deep water: a bridge until fire melts it.</summary>
    Ice,

    /// <summary>Shallow water: walkable. It conducts, and freezes into <see cref="Frost"/>.</summary>
    Puddle,

    /// <summary>A frozen puddle: walkable, and it no longer conducts.</summary>
    Frost,

    /// <summary>Walkable, conducts electricity.</summary>
    Plate,

    /// <summary>Walkable, burns and carries fire to the next oil.</summary>
    Oil,

    /// <summary>A crate that fell into deep water: a bridge that never melts.</summary>
    Planks,
}

/// <summary>What stands on a cell and blocks the way.</summary>
public enum Block
{
    /// <summary>Nothing: the cell is free.</summary>
    None,

    /// <summary>Indestructible.</summary>
    Wall,

    /// <summary>Burns, and slides when wind hits it.</summary>
    Crate,

    /// <summary>Melts into a puddle.</summary>
    IceBlock,

    /// <summary>Conducts electricity; only plasma breaks it.</summary>
    Metal,

    /// <summary>Conducts; once powered, it stays on. Doors open when all of them are.</summary>
    Generator,

    /// <summary>Opens when every generator is powered.</summary>
    Door,

    /// <summary>A fire that never dies on its own: ice puts it out.</summary>
    Flame,
}
