# FC practice project

- Keep flight, drill scoring and positional callouts in `Assets/FC/Core`. Both clients compile these files. Keep this code compatible with Unity 6.3 and .NET Standard 2.1. Inputs are frame deltas in degrees or normalized axes. World units are metres, Y is up, +Z points offshore.
- Put platform input, drawing, HUD and cursor/focus management in the relevant client. Preserve the sign of yaw/pitch and the distinction between body and view direction across both clients.
- For parallel changes, agree on the shared API first. Assign separate owners for simulation, environment and presentation. One integrator checks both clients and the playable build after the changes come together.
- Run the focused console suite after shared behavior changes. For rendering or controls, also launch the Windows client. Its `--screenshot <path.png>` and `--second` switches capture the normal graphics path. Verify Unity Play Mode when an editor is available.
- Keep Unity asset metadata with its source. Builds, imported caches and machine-specific tools are local.
