#Basic Input in Unity

Alright, this is a guide to get Xbox One controller support in your unity project.


First off, you need to place the file `BasicCameraControl.cs` in the folder `./ProjectName/Assets/Scripts/`. If the folder "Scripts" doesn't exist, create it. Second, you need to place the file `InputManager.asset` into the folder `./ProjectName/ProjectSettings`. 

Its important you know how to actually link scripts in your project. I'd explain this terribly, so I'll link this:

http://docs.unity3d.com/Manual/CreatingAndUsingScripts.html

Make sure to read the **Controlling a Game Object** section. I'll summarize that when you want to link a script, click and drag it from the _Project_ section on the bottom of the Unity editor to the desired game object in the _Hierarchy_ section to the left. In our case, you'll want to drag `BasicCameraControl.cs` onto _Main Camera_. Once linked, click the play button at the top of the editor to run the scene. It takes a few seconds to get started, usually. Also, it might help to place down a plane or two so you can have a reference point for your movement.

On the note of the InputManager, it can be accessed via `Edit > Project Settings > Input` in the Unity editor. Its the same configuration distributed by Oculus, reconfigured for an XBONE controller. Besides, we all need to use the same configuration for input axis names, so these seemed agreeable enough.

Here's the two necessary files:

<a href="./BasicCameraControl.cs">BasicCameraControl.cs</a><br>
<a href="./InputManager.asset">InputManager.asset</a>

Also, I added mouse and keyboard support too, in case someone didn't have an XBONE controller.

Other helpful links:

http://docs.unity3d.com/ScriptReference/Input.GetAxis.html <br>
http://docs.unity3d.com/Manual/ConventionalGameInput.html