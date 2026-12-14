Sami Lawrence -
Added code to MapObject.cs to have the icons visible on the icon map screen. I put the finish goal icon on the goal post
at the end of the course by attaching the MiniMapComponent.cs file to it and using the finishIndicator.png to add as the
icon in the component. The check points were done by creating four empty game objects, attaching MiniMapComponent.cs to
all of them, setting waypointIndicator.png as the icon, and setting their coordinates to the desired locations on the
track.

Coordinates of each waypoint as follows:
*  157.3 / 0 / 140.5
*  0 / 0 / -8.9
*  281.3 / 0 / -45.4
*  281.9 / 0 / 93.3
