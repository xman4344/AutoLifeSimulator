# Vehicle service and parts foundation

This branch adds a first-pass Godot 4 gameplay model in
`scripts/vehicle_service_system.gd`.

## Included rules

- Component condition and an in-game diagnosis report.
- Diagnosis distinguishes maintenance, repair recommendation, and major repair or optional replacement.
- Repair is blocked when the required tool is not owned; replacement is never forced by diagnosis.
- New, refurbished, and used replacement parts have different prices, initial condition, and expected-life factors.
- Parts orders charge the player, then deliver after a short base delay plus distance-based travel time.
- Delivered orders can be installed only when the required tool is owned.
- Manual pushing calculates required force from vehicle mass and road slope, and adds capacity for NPC helpers.

## Current limitations

This is a gameplay-logic foundation, not a finished repair feature. It is not yet connected to the driving scene or an interactive delivery/installation screen. The current model also does not yet save orders, money, tools, or component condition between sessions. Real vehicle physics effects, NPC navigation/animation, shop stock, and courier movement remain to be integrated.

## Verification

The source has been added to the Godot project, but no Godot runtime or Android device test was available during this change. Do not mark the feature production-ready until the project imports, the methods are exercised in Godot, and Android performance/input are checked.
