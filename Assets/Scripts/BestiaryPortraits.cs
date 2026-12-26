using System;
using UnityEngine;

public sealed class BestiaryPortraits : ScriptableObject
{
    [Serializable] public sealed class Portrait { public string speciesId;public Sprite sprite; }
    public Portrait[] portraits;
    private static BestiaryPortraits asset;
    public static Sprite Get(string id)
    {
        var thematic=ThematicWildlifeArt.Portrait(id);if(thematic!=null)return thematic;
        if(asset==null)asset=Resources.Load<BestiaryPortraits>("BestiaryPortraits");
        if(asset==null||asset.portraits==null)return null;
        foreach(var portrait in asset.portraits)if(portrait!=null&&portrait.speciesId==id)return portrait.sprite;
        return null;
    }
}
