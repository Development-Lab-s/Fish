USING THE SCRIPTS
The package contains two scripts - Shoal and ShoalManager.
 ShoalManager is the spawner, and needs to be attached to an
 empty GameObject. The fish will spawn around this GameObject.
 Drag your terrain object into the Terrain field in the inspector,
 drag your water plane into the Water Plane field, drag your fish
 prefab into the Fish Prefab field (the fish prefab must have the
 Shoal script attached to it in order to work properly), set the
 swim limits (the y limit is not important, as it will be determined
 by the terrain level and water level) and set Num Fish to be the
 number of fish you want spawned.  Finally, set the minimum and 
 maximum speed, and the animation speed, if you want.  You can 
 ignore the other fields, as they will be controlled by the script.
 You can also ignore the  settings in the Shoal script, as they are
 also controlled within the script.

