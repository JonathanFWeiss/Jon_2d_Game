using UnityEngine;

public class Beetle : GroundWalkerEnemy
{
    protected override void Awake()
    {
        ThematicWildlifeArt.Attach(this,false);
        base.Awake();
        coinDropCount = 3;
        Debug.Log("Beetle Awake");
    }
}