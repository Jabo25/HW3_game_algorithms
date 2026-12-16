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


#Requirement 2
Joshua Jacobs added the CatmullRom spline NPCcar to the code. This covers Requirement 2 of the homework. 
Getting this to work and steer was confusing since and required me to add breaking on negative slopes and breaking when the car turned its wheels more than ten degrees. Every 10 degrees of turn, more breaking and an acceleration value were required. 

Functions in this code:

Awake(): gets the Rigidbody which is used to get the cars speed.

getWaypoints(): This takes the waypoints added to the map off of a list. It takes them from the hierarchy. 

getLength(): gets the length of the spline segment. 

getU(): Finds the closest position along the spline to the car in the desired direction and returns the corresponding U value. 

GetLookAheadPoint(): Gets a target point ahead of the car along the spline based on the look-ahead distance.

CalculateMoveInput(): this calculates the move input, and if the car is on a negative slope, it sets move direction to negative. 

calculateSteerInput(): calculates steer input by using the cosine cross product dot product formula which I accomplish through signedAngle. 

calculateBrakeInput(): Breaks if speed is too high. 

EvalSpline(): this was taken from one of the previous activities that were done in class. 

SetInputs(): It retrieves waypoints by calling GetU and then passes those waypoints through CalculateMoveInput(), calculateSteerInput(), and 

calculateBrakeInput() to find the break and steering inputs. 

