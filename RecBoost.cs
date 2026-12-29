using System;
using GTA;
using GTA.Native;

// Frees up headroom for screen recording: fewer cars and people, less detail far away
public class RecBoost : Script
{
    // 1 is the normal game. Lower is lighter and emptier
    private const float People = 0.3f;
    private const float Cars = 0.3f;
    private const float Detail = 0.7f;

    public RecBoost()
    {
        Tick += OnTick;
        Interval = 0;
    }

    private void OnTick(object sender, EventArgs e)
    {
        Function.Call(Hash.SET_PED_DENSITY_MULTIPLIER_THIS_FRAME, People);
        Function.Call(Hash.SET_SCENARIO_PED_DENSITY_MULTIPLIER_THIS_FRAME, People, People);
        Function.Call(Hash.SET_VEHICLE_DENSITY_MULTIPLIER_THIS_FRAME, Cars);
        Function.Call(Hash.SET_RANDOM_VEHICLE_DENSITY_MULTIPLIER_THIS_FRAME, Cars);
        Function.Call(Hash.SET_PARKED_VEHICLE_DENSITY_MULTIPLIER_THIS_FRAME, Cars);
        Function.Call((Hash)0xA76359FC80B2438E, Detail);   // detail distance
    }
}
