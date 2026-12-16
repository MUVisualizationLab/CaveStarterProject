# CaveStarterProject
A Unity project template for use in the Marquette Visualization Lab's new Cave setup. This repository provides several common features that will make starting up a new project for this space simple. This project requires Unity 6.3 LTS, with standard packages only (UI, Input System, URP, and TMPro). You can use either the whole project as a starting point, or just add the *MU_CaveKit.unitypackage* to an existing project.

## The Camera System:

The new Cave system is a direct view curved LED wall, with a screen resolution is 6720x2430. This extremely wide aspect ratio (2.77:1) produces a high amount of perspective distortion when using a single planar camera, so this camera rig provides a more suitable camera projection. The shape of the wall is cylindrical, so we use a cylindrical projection that maintains straight vertical and radial lines as the viewer's head pans around the room. A 'panini' projection is also available to make the perspective distances feel more consistent across the whole field of view.

The technique is to render to render to two cubemap textures, one for each eye, then use a shader to map the cubemap to a screen projection. The prefab also supports stereoscopic rendering through several different packing methods (but not quad buffered currently).

## The Movement system:

The interactions are designed to be used with a standard XInput gamepad, but any gamepad that Unity supports is supported. It uses a fairly standard dual stick movement, with a couple tweaks to reduce nausea on a large screen format. The 'pivot' variable can be used if you want the camera rig's origin to be on the floor, but still pivot around a head.

If your project has situations in which you want to use the joysticks for other things, the mover class contains a global public variable. Set *mover.enableMovement* temporarily to block the movement.

### Gamepad:

1. The left stick moves the camera rig on the floor plane. Hold the left shoulder button to enable altitude control.
1. Hold the right shoulder button to boost movement speed.
1. Press down on either stick to reset the rotation.

### Keyboard:

- **WASD** controls camera movement. 
- **Q E** controls altitude.
- **Arrow keys** rotates the camera.
- **R** resets the camera rotation. 

### To Do:
The movement system does not utilize collisions or rotation limits. Mouse controls will be added soon. 

The camera system has not been configured for the wall's custom display output mapping yet. Stereoscopic projection is not fully ideal yet, but will soon use an ODS (omnidirectional stereo) style mapping.

### Useful Reading:
- https://www.videopoetics.com/tutorials/capturing-stereoscopic-panoramas-unity/#introduction
- https://developers.google.com/vr/jump/rendering-ods-content.pdf
- https://ft-lab.github.io/VRPanorama/unity_odsTest_en.html
- https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/stereo-rendering/single-pass-stereo-rendering
- https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/playersettings/stereoscopic3 (Quad buffered is still in Unity, but deprecated in the drivers)
	
	