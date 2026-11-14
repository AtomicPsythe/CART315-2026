11/7/2026

- duplicated the walking sim project to make v2
- brainstormed some possible improvements and ideas
- came up with the following:
	- make paths in the forest with gates that open and close at will (look at what we did during class) -> like until dawn opening and closing gates
	- add piles of snow, leaves blowing in the wind, branches on the ground and make paths of snow where people have walked
	- make decisions appear in certain areas in the environment
	- sound goes mute when you are in a specific area in the scene
	- stamina bar
	- toggleable flashlight
- after thinking on these improvements, i decided to go with the toggleable flashlight, improving the environment look with piles of snow, leaves blowing in the wind and branches and leaves on the ground, and add an explorable cabin in the distance maybe. 
- i first started with the toggleable flashlight, where i created a script that would slowly tick down the flashlight's battery over time when its in use and would dim when the flashlight is below 30% and would turn off when it reaches 0%. i made it toggleable using the F key so it isn't on all the time
- i used the following click sound effect for when it turns on and off
	- https://pixabay.com/sound-effects/technology-turning-on-and-off-a-flashlight-click-sound-502512/
- i also added a panting noise for whenever the player is in motion to make the experience feel more real and alive
	- https://pixabay.com/sound-effects/film-special-effects-panting-7108/
- when making the flashlight, I thought to myself if there should be a way where the player can recharge their battery, so I decided to add floating battery collectibles around the map. the battery collectible was used via the following asset from the unity asset store
	- https://assetstore.unity.com/packages/3d/props/simple-gems-and-items-ultimate-animated-customizable-pack-73764
- i also added a spot light to the battery so it looks like its shining in the distance to attract the player towards it. in doing so, i also added a battery collectible script so that it can be collected and naturally recharge the flashlight's battery
- the next improvements that i need to work on are to scatter the batteries across the map, look into potentially adding a script to make the weather feel more random, add more piles of snow and scatter leaves and sticks/branches around the map, and potentially look into adding a cabin somewhere in the terrain
- i also need to solidify my gameplay element for the project

11/8/2026

- scattered 6 batteries across the terrain
- duplicated the blizzard twice, made one version more erratic and chaotic and made the other version more serene and calm so that the blizzard looks and feels more realistic and less calculated and organized
- after testing the walking simulator, I am satisfied with the way the panting is already being translated, so that is no longer an edit that needs to be done
- have to search for piles of snow, rocks, leaves, and branches assets to add and scatter across the terrain 

11/9/2026

- had a potential idea for a gameplay goal for the player, where 3-4 parts of a note are scattered along the terrain and the player has to find them in order to "complete" the walking simulator. work in progress idea but can be fun to implement
- imported the following asset pack into the project, as it contains a lot of useful environmental elements that are already covered in snow and a low poly cabin and chest that I can use for the the player to explore and find collectibles
	- https://assetstore.unity.com/packages/3d/environments/landscapes/lowpoly-forest-pack-winter-129565
- scattered some snowy grass, rocks, and tree stumps around the environment to make it look more real and natural. added a well in the center of the terrain and a cabin with a chest inside for the player to find and explore. 
- will look into adding more rocks/trees/logs/tree stumps around the terrain
- have to look into making/finding the note asset to scatter around the terrain for the player to find to reveal some kind of hidden message
- still need to figure out how to add piles/lumps of snow on the terrain (can also be an asset that I can find)

11/10/2026

- added a couple more pieces of grass, tree stumps, and rocks in the environment
- also added a well far in the distance 
- found and followed this unity tutorial for the paper note asset
	- https://www.youtube.com/watch?v=cMTCx4_5Jqc
- tomorrow i will be following said video to create the paper notes and scatter them around the map

11/11/2026

- as a result, i made the 3 note assets and scattered them around the map where each note reveals part of a full message and the goal is to find all 3 of them to complete the game (inspired by Slenderman + main gameplay mechanic)
- i also imported this font from google fonts since it seemed to fit the horror aesthetic im trying to achieve
	- https://fonts.google.com/specimen/Reenie+Beanie?preview.script=Latn
- the asset pack where the battery was from included a script for the items to rotate on an x/y/z axis, so i copied that onto the notes items so that they match the look and rotation of the batteries
- i also imported and attached the following paper flip sound effect for when the player interacts with the notes
	- https://pixabay.com/sound-effects/page-flip-smaller-page-453027/
- i used the following asset from rawpixel for the paper when the player interacts with it and has the message written upon it
	- https://www.rawpixel.com/image/6515843/png-torn-paper-texture
- to ensure that all 3 notes are collected before completing the game i made a script called NoteController which checks if all 3 notes are collected, and if they are fades to the GameEnd scene which reveals the full message and then reveals a woman screaming, which is an audio i found from pixabay
	- https://pixabay.com/sound-effects/horror-woman-screaming-sfx-screaming-sound-effect-320169/
- for a nice quality of life change, i can include a note counter below the battery percentage stating how many notes the player has found and how many are missing
- still need to look into finding/making an asset for the piles of snow to scatter around the terrain
- can always look into adding more environmental elements to populate the space
- i also wanted to add wood crackling, howling, and/or other creepy sound that play in the environment but only occasionally to psyche out the player and add to the ambiance, so that is also something i have to look into 
- another nice quality of life change i can add to the GameEnd scene is to have it transition back to the beginning of the WalkingSim scene so it has a smooth loop for the gameplay

11/12/2026

- presented the WIP to the class and teacher and received the following feedback:
	- add footprints in the snow leading towards the notes to guide the player in the right direction (gives incentive to use the flashlight)
	- make certain areas darker to give incentive to use the flashlight
	- add a sound that gets stronger around the messages to guide the player in that direction

11/13/2026

- sourced this asset that includes snow piles and placed they around the terrain
	- https://assetstore.unity.com/packages/3d/environments/low-poly-winter-log-cabin-pack-347838

11/14/2026

- created a script with an array that contains all of the random noises and sounds i want to have play at random times around the player and used vector2 and vector3 to create a radius around the player that will have one of the random sounds play within said radius making it sound either super close or super far
- here are the sounds i imported and used for this:
	- https://pixabay.com/sound-effects/film-special-effects-wooden-crate-smash-1-387904/
	- https://pixabay.com/sound-effects/nature-branches-snapping-northern87-14544/
	- https://pixabay.com/sound-effects/film-special-effects-heavy-walking-footsteps-352771/
	- https://pixabay.com/sound-effects/nature-footsteps-in-snow-335506/
	- https://pixabay.com/sound-effects/nature-branch-drag-329004/
	- https://pixabay.com/sound-effects/nature-wolf-howling-type-04-293317/
- once that was made i added the sounds and it worked flawlessly!
- i also used the decals once again to place my footprint material around the terrain where the notes are to guide the player in that general direction
- edited the GameEnd script so that the end of the game loops back to the beginning of the walking simulator