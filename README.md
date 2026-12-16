## About the Bug

When your partner arrests a suspect during a pursuit, you may become unable to enter your own police vehicle.

This appears to be related to how LSPDFR handles backup officers. Normally, when a backup officer arrests a suspect, they escort the suspect to their police vehicle. The same behavior appears to affect the partner, preventing the player from entering their own vehicle.

## How It Was Fixed

The solution is relatively simple: retrieve the partner's ped and clear its `LastVehicle` reference, preventing the partner from treating the player's vehicle as its own.


Feel free to modify, improve, or contribute to the code. :)

## Credits

- **Code Research & Development:** Mr.KobraX (No AI used)
- **Policing Redefined:** PR Team
