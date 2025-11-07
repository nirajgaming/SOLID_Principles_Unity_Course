using UnityEngine;
using System;

public static class TankGameEvents
{
    public static Action OnGameStarted;
    public static Action OnGameEnded;
    public static Action OnTankDamaged;
    public static Action OnProjectileFired;
    public static Action OnDroneDamaged;
}
