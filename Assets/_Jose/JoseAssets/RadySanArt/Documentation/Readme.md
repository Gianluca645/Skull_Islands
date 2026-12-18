                   ### MODULAR MEDIEVAL KIT ###



Created by RadySanArt



A modular low-poly stylized exterior kit for creating medieval villages, fortresses, castles and fantasy environments in Unity.



           ## Quick Start ##



1- Import the package into your Unity project.

2- Open the Demo Scene to explore the included modular assets in a fully assembled medieval environment and see examples of their placement, composition and material setup.

RadySanArt/RSA_ModularMedievalKit/Scenes/RSA_ModularMedieval_DEMO



3- Browse the ready-to-use prefabs here:

RadySanArt/RSA_ModularMedievalKit/Prefabs/



4- Drag and combine modular pieces to create your own environments.



           ## Requirements ##



- Unity version: Unity 6.3 LTS / (6000.3.17f1)

- Render pipeline: URP

- Supported platforms: PC (Windows) tested. Compatibility with macOS, mobile devices and consoles is possible but has not been tested and is not guaranteed.


          ## Dependencies ##

- Universal Render Pipeline (URP) is required.

- No third-party assets or external packages are required.


        ## Included Content ##



- 80 Modular building pieces

- 57 Props and decorative assets

- 33 Vegetation assets

- 21 Structural Prefabs

- 3 Materials

- 5 Textures

- 1 Demo Scene



        ## Folder Structure ##



- Meshes — Source meshes and FBX files.

- Materials — Materials used by the kit.

- Prefabs — Ready-to-use prefabs.

- Scenes — Demo scene and Asset scene.

- Documentation - Readme.

- Shaders - Custom shaders used to create the main materials.

- Textures - Textures used by the kit.

- PostProcesing - Volume used for the Demo Scene.



         ## Textures ##


This kit includes five textures with different resolutions:

- Atlas_BaseColor — 2048x2048 texture. Contains 16 different base-color variants.

- Atlas_Normals — 1024x1024 texture. Contains 4 different surface-detail variants.

- Gradient_Palette — 512x512 texture. Contains gradient and solid-color variations.

- RGBA_Mask — 512x512 texture. Stores material masks: metallic (R), emission (G), transparency (B,A).

- Roughness_Mask — 512x512 texture. Controls surface roughness.


          ## Materials ##



The kit uses three main materials:



- Atlas_Mat — Uses Atlas_BaseColor and Atlas_Normals for the modular architectural assets, with custom metallic, smoothness and normal values.

- Props_Mat — Uses the gradient palette and solid colors for props. It also uses masks to control metallic and smoothness values.

- Water_Mat — A simple stylized water material.

It also includes two simple skybox materials.



        ## Performance ##



- Style: Low-poly / stylized

- Material setup: 3 main materials

- Average triangle count: approximately 340 triangles per asset (Triangle counts vary depending on asset complexity. Most modular building pieces and props use substantially fewer triangles; higher counts correspond to prefabs or more detailed assets).

-Triangle count per asset: large ~ 5k tris, medium ~ 900 tris, small ~ 20 tris

For best performance, use Unity's batching and GPU instancing.



           ## Notes ##



- The demo scene is intended to showcase the kit. Open it to see how the assets look in a fully assembled medieval environment.

- The package includes ready-to-use Unity Prefabs for the modular assets. The FBX meshes located in Meshes/DemoScene_Only are internal dependencies used exclusively by the demo scene and are not intended as standalone prefabs or as part of the modular asset library.

- This package does not include characters, animations or gameplay systems.

- The included demo scene uses Unity Procedural Skybox shader.

- Promotional images and video may show Skybox 74 by FreeStylized. This skybox is not included in the package.

- Skybox 74 is used in promotional media under FreeStylized's Royalty-Free License for commercial and non-commercial use:

  https://freestylized.com/disclaimer/

- Lighting and render results can vary depending on the lighting setup and project settings.

      ## Blender Source File ##

A Blender source file is included for advanced customization.

Location:

Source/Blender/ModularMedievalKit_Assets.blend

You can use this file to:
- Edit mesh geometry
- Move, scale or rotate UV islands
- Reassign UV islands to different areas of the shared color palette
- Create custom color variations for props
- Export modified models as FBX for use in Unity

Important:

- Blender is required to edit the source file.
- After modifying a model, export it as FBX and import it into Unity.
- Modified models may need to be assigned to new or updated prefabs.
- The included Unity prefabs are ready to use as provided; changes made in Blender are not automatically applied to them.



         ## Support ##



For support, bug reports or suggestions:



- Email: radysan.art@outlook.com

- Publisher: RadySanArt


      ## Version History ##



        ### 1.0.0 ###



- Initial release

- 170 modular low-poly assets

- 21 prefabs ready-to-use

- 2 main materials

- Demo environment scene

- URP materials and prefabs

