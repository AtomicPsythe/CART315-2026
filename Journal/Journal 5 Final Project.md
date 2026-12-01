11/20/2026

- constructed the museum space with each room and lights in blender
- imported it into unity, failed a couple times because of the way it was imported (normals were inverted, lights didn't import correctly)
- finally imported correctly, fixed the shadows on the lights as some of the lights were too strong and the shadows became too overbearing
- placed the player in their office where the game begins
- next goals are to still adjust some of the lights to make sure they look appropriate and realistic to each space, find materials to apply to all of the objects and find assets to import to populate each room

11/21/2026

- went back into blender to separate each face in every space so that they can each have their own material assigned to them in unity
- created and applied the materials for the walls, floors, and stairs, imported a wood texture for the floor
	- https://assetstore.unity.com/packages/2d/textures-materials/floors/free-parquet-texture-315966
- adjusted more of the normals for some of the rooms for visual clarity
- had to readjust and reimport the stairs exiting the main gallery space since i forgot to separate some of the faces
- imported the following museum asset pack from itch.io to populate the museum
	- https://viravoloshyn.itch.io/museum-asset-pack
	- been placing certain objects around the museum (railings, columns, paintings, rope barriers, benches, tables, etc.)
- imported the follow two sculpture assets to have better looking sculptures in the main gallery area
	- https://assetstore.unity.com/packages/3d/props/bust-of-sappho-260986
	- https://assetstore.unity.com/packages/3d/props/discobolus-statue-107544
- imported the following ancient pots asset pack to add to the hallway area of the museum
	- https://assetstore.unity.com/packages/3d/environments/historic/ancient-pots-181443
- imported the following office asset pack to populate the lobby area, but ended up finding great assets such as lights, tables, chairs, and couches that i can use for other rooms as well
	- https://assetstore.unity.com/packages/3d/props/interior/office-pack-free-258600
- more or less finished populating the gallery space, still need to add, find and import additional assets for the other rooms (lobby, office, hallway, inventory, electrical room)

11/22/2026

- used the office asset pack to fill in the office space with a variety of objects
- scaled down the gallery and lobby assets, as they were too tall for the player, as well as scaled up the player's height 
- added the following warehouse asset pack for the inventory room
	- https://assetstore.unity.com/packages/3d/environments/warehouse-pack-free-low-poly-warehouse-essentials-407032?srsltid=AYCX9vK_Iowm8jsBT7-v0fRRpleYZm9wqaM5988DTCIp_q2TSWG510qG
- added the following three asset packs for the electrical room, meant for the electrical box the player interacts with to turn the power on, the padlock that the player need to put the code into, and pipes to populate the ceilings
	- https://assetstore.unity.com/packages/3d/props/electrical-shield-118266
	- https://assetstore.unity.com/packages/3d/props/interior/padlock-with-password-225067
	- https://assetstore.unity.com/packages/3d/props/industrial/pipes-free-collection-215079?srsltid=AYCX9vJoBM70WlNkaSWCuwfxYql-T7gu1JdJ8i5KKA_267M0Hs_3Hz1P

11/23/2026

- added materials to all of the prefab objects that did not have already assigned materials (rope railing, painting frames, art piece information stands, exhibit stands)
- imported the following door asset pack from the unity asset store as it contains door assets as well as functional code for the doors to open and close based on proximity. will need to tweak this going forward to have some doors be openable via key then be openable based on proximity
	- https://assetstore.unity.com/packages/templates/systems/easy-door-system-309567
- still need to go back in and adjust some of the width and height of the doors to make sure they are all accurate size wise to the player
- here are the remaining goals to achieve:
	- add light models to the rooms and find a way to turn them on and off
	- create or import images for the paintings and art piece information stands to fill the empty material slots
	- come up with riddles for the art piece information stands that will lead the player to the front desk which has the keys to all of the museum rooms (make sure the doors are only openable via key at first then be able to pass through them freely after) (task 1)
	- make paper collectibles for the inventory room with parts of a 4 digit code on each to unlock the electrical box (task 2)
	- once in the electrical room the player has to choose between one of three electrical boxes in which the code applies to and turns the power on, when they choose the correct electrical box they have to play a game where the player connects the same colored wires to each other to turn the power back on which opens the front door allowing them to leave (task 3)
	- have a time indicator on the top left/right corners which states what time it is. if the clock hits midnight the game resets itself and the player has to do the tasks all over again (can have time go by faster every time it resets)
	- create the outdoor area once the player leaves the museum (doesn't have to be super detailed)

11/26/2026

- created the ui, ticking down time, and reset for the game via what time it is in relation to midnight 
- used and imported the following font from DaFont as it was the most accurate clock font I could find:
	- https://www.dafont.com/ds-digital.font
- fixed the lights in all of the rooms and started adding physical lights on the ceiling, still need to add a physical object for the spotlights and follow the rest of the to-do list

11/27/2026

- added the remaining cone spotlights to the gallery space and tweaked the shadows on the lights so they appear more realistic on the walls
- added a flashlight to the player (followed the same settings as the walking simulator's flashlight)
- made a script for the power being on and off across the museum (including the emissions on the game object's materials)
- replaced the doors with the doors from this asset pack as they looked like more realistic doors that would be found in a museum setting, as they have handles with keyholes, and since some doors require keys to access them it worked a lot better. i did utilize the opening and closing door script from the previous door asset pack on these since that did function as intended and i wanted to keep that
	- https://assetstore.unity.com/packages/3d/props/free-doors-with-keys-ready-to-open-349626
- in that same vain, i imported an asset pack containing two types of keys that i placed in the scene for the player to pick up and use on the appropriate doors in order to access those respective rooms:
	- https://assetstore.unity.com/packages/3d/props/tools/simple-low-poly-keys-3digitalis-231162
- configured the EasyDoor (script name from previous door asset pack) prefabs throughout the museum
- created a key pickup script, imported the crosshair game object and raycast script from the walking simulator for the interactable objects
- created a script for the locking and unlocking of the electrical and inventory rooms, where they will remain locked until the player has picked up the appropriate keys for each room

11/28/2026

- created the paper notes that the player has to interact with in the inventory
- made them using the following image from Vecteezy:
	- https://www.vecteezy.com/png/81827478-professional-sticky-note-mockup-for-messages-reminders-and-branding-designs
- imported the following font from 1001 Fonts as it was the closest to handwriting:
	- https://www.1001fonts.com/dirty-enough-font.html
- imported the following asset pack from the unity asset store to have an outline on objects that are interactable, to make them easier to spot out for the player:
	- https://assetstore.unity.com/packages/tools/particles-effects/quick-outline-115488
- expanded my raycast script so that it detected when the crosshair was hovering over an interactable object and would highlight it using the outline asset pack
- created papernote.cs to make the notes interractable using E to view them and E to unview them
- ran into many issues with box colliders not picking up the intractability of the notes, wanting to disable the player but would disable the keyboard as well and clicking E too fast on the notes would not trigger them to open, but ended up working them out!
- moved onto the padlocks in the electricity room, where i made the electricitypadlock script by following this youtube video on how to make an interactable lock:
	- https://www.youtube.com/watch?v=YICmRoYrfeY
- edited the raycast script again to have the player's crosshair notice the locks, as they are interactable
- edited electricitypadlock.cs so that each padlock had its own independent code instead of all following the same code
- made a submit button for the player after they have input a code for better quality of life when playing
- added audio and status text feedback for correct and incorrect codes, as well as a message that appears if the player guesses the code for the incorrect electrical box, guiding them to try the other ones
- have to still come up with the riddles on the art stands in the gallery to guide the player to the keys, and come up with the text on the notes that will give the player the 4-digit code for the padlock
- will focus tomorrow on creating and wiring the colored wire connecting game which will turn back on all of the power, after successfully unlocking the correct padlock for the electrical box

11/29/2026

- constructed the wire game puzzle UI interface using a new canvas, UI images and UI panels
- created wiregame.cs and followed a combination of the following two videos to construct the base of the mini game:
	- https://www.youtube.com/watch?v=n2cYUbtt28M&list=PLrw9uFU6NhfOnEhqi7DRbx-eXiTrmbVGD&index=3
	- https://www.youtube.com/watch?v=1feWTGGjv_0
- encountered many issues with the mini game not appearing and the game completely freezing after the padlock sequence, but realized the main reason it wasn't working was because the videos did not build their mini games using the UI canvas. therefore, I added IBeginDragHandler, IDragHandler, IEndDragHandler, and RectTransform so each wire moves  from its left socket, rotates toward the cursor, stretches, and snaps onto its matching color
- next configured the mini game so that once all of the wires were connected to one another, the UI goes away, the player regains control of themselves, the power is restored, and the exit doors are unlocked
- encountered many issues with the wire game not appearing after the padlock sequence still, realized the issue lied in the electricitypadlock.cs script, as I needed to define the transition there without unfreezing the player in between the transition from one mini game to the other
- realized during testing that I never locked the exit doors, so I added a power restored condition to the lockedunlockeddoors.cs script to give the option of setting doors to be unlocked via power instead of a key like the inventory or the electrical room
- now i can make the end sequence of the game, finalize the riddles in the gallery, the note contents in the inventory, add textures for the various paintings, and add various sounds across all elements of the game!

11/30/2026

- found and imported a bunch of sounds from pixabay for either interacting sounds, player sounds, ambiance music, or sound effects
	- https://pixabay.com/sound-effects/household-indoor-footsteps-6385/
	- https://pixabay.com/sound-effects/household-opening-door-411632/
	- https://pixabay.com/sound-effects/film-special-effects-opening-the-front-door-210347/
	- https://pixabay.com/sound-effects/film-special-effects-llaves-5keys-5-338162/
	- https://pixabay.com/sound-effects/film-special-effects-paper-collect-3-186600/
	- https://pixabay.com/sound-effects/household-old-padlock-73429/
	- https://pixabay.com/sound-effects/film-special-effects-slow-cinematic-clock-ticking-357979/
	- https://pixabay.com/sound-effects/technology-low-ui-error-buzz-608634/
	- https://pixabay.com/sound-effects/film-special-effects-marimba-ui-ding-correct-4-443248/
	- https://pixabay.com/sound-effects/film-special-effects-mouse-click-405462/
	- https://pixabay.com/sound-effects/household-lamp-buzz-6132/
	- https://pixabay.com/sound-effects/film-special-effects-high-voltage-spark-486895/
	- https://pixabay.com/sound-effects/film-special-effects-electricity-buzz-404226/
	- https://pixabay.com/sound-effects/film-special-effects-lightning-magic-4-378647/
	- https://pixabay.com/music/mystery-creepy-horror-ambience-381940/
	- https://pixabay.com/sound-effects/film-special-effects-whoosh-bright-panning-6-620360/
	- https://pixabay.com/sound-effects/film-special-effects-nuclear-alarm-type-beat-386174/
	- https://pixabay.com/sound-effects/film-special-effects-typing-sound-02-229861/
	- https://pixabay.com/sound-effects/film-special-effects-metal-beaten-sfx-230501/
- imported the following image to serve as the main menu and control menu backgrounds:
	- https://www.turbosquid.com/FullPreview/2024333?dd_referrer=https%3A%2F%2Fwww.google.com%2F
- created the main menu, controls, context, and game end scenes
- created the art stands (for the interaction with the art stands -> followed the same code as the paper notes in the inventory with minor tweaks), the context scene (followed the same code as the game end scene with the typewriter and button with a fade in and out), the game end scene (typewriter style writing, with a fade in and out from the end sequence, and a button that prompts the player to play again or go back to the main menu if they wish), the game end trigger (when the player exits the museum, they step on the exit grounds and triggers the game end sequence), the main menu manager (to configure all of the buttons), and the menu music manager (to have the museum ambiance music play while the player peruses the menus)
- added the image assets for the various paintings in the galley
	- https://lescollection.com/blogs/journal/art-mythology?srsltid=AY6E962wKJ3CQS7iQjOwIdiEpAYxbZqK1jUpoFyi5f--dil0nIvPuc9o
	- https://www.coolstoriesabout.art/p/famous-greek-mythology-paintings
	- https://www.greekmythologyinart.com/lamia-2-waterhouse.html
	- https://www.theoi.com/articles/what-are-the-most-famous-greek-mythology-paintings/
	- https://artincontext.org/famous-greek-paintings-of-gods/
- edited the electricitypadlock (for sound), papernote (note contents), raycast (to include the new interactable objects), timemanager (to log the times when the power came back on, the amount of player loops and when the player escaped the museum for the end sequence) , and wiregame (for sounds) scripts
- the game is basically done from this point, all that is left to do is to playtest it a couple times and make sure everything works as intended and it is done!