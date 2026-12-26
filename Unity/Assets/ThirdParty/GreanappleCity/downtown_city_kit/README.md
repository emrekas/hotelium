# Downtown City Kit
by Greanapple Games

Modular low-poly city kit with PBR textures. It includes 9 buildings, each with a LOD1 version, 7 road and sidewalk tiles, 11 street props and a ready-made sample city block.

## Folder layout
- models/{buildings,roads,props}/*.gltf + .bin: glTF 2.0 (separate). The textures are shared from textures/.
- textures/: 31 shared 1024 px PBR maps (_diff albedo, _nor normal (OpenGL), _arm AO/rough/metal).
- textures_512/: the same maps at 512 px for low-end GPUs. To use them, swap this folder in for textures/.
- fbx/: FBX copies (no embedded textures, so you need to assign the materials from textures/).
- scenes/sample_block.tscn: Godot 4 sample block with 118 placed instances. scenes/sample_block.gltf is the same block as one merged file.
- screenshots/: the cover and preview renders.

## Specs
Units are metres, Y-up and -Z forward. Pivots sit at bottom centre. Road tiles are on a grid.

## Godot 4
Copy the whole folder into your project and keep textures/ beside models/, because the .gltf files point to ../../textures/.
Then open scenes/sample_block.tscn.
The kit is tested for the Compatibility renderer and is light enough for integrated GPUs. Use the LOD1 files, or Godot's automatic LOD, for distant blocks.

## Triangle counts
- bldg_shop_brick_2st: 532 tris (LOD1 292 tris), height 8.7 m, footprint 8x12 m
- bldg_shop_brick_3st: 868 tris (LOD1 388 tris), height 12.0 m, footprint 10x14 m
- bldg_shop_stone_4st: 1324 tris (LOD1 508 tris), height 15.3 m, footprint 12x14 m
- bldg_shop_brick_6st: 1360 tris (LOD1 544 tris), height 21.9 m, footprint 10x14 m
- bldg_apartments_5st: 2104 tris (LOD1 652 tris), height 18.6 m, footprint 16x14 m
- bldg_corner_4st: 2504 tris (LOD1 908 tris), height 15.3 m, footprint 14x14 m
- bldg_corner_4st_L: 2504 tris (LOD1 908 tris), height 15.3 m, footprint 14x14 m
- bldg_bank_3st: 1986 tris (LOD1 710 tris), height 14.0 m, footprint 18x16 m
- bldg_office_tower_10st: 1384 tris (LOD1 928 tris), height 38.3 m, footprint 20x20 m
- road_straight: 186 tris
- road_crossroads: 212 tris
- road_t_junction: 198 tris
- road_corner: 180 tris
- road_crosswalk: 198 tris
- road_sidewalk: 12 tris
- road_curb: 12 tris
- prop_streetlight: 116 tris
- prop_traffic_light: 416 tris
- prop_bench: 132 tris
- prop_trash_can: 116 tris
- prop_fire_hydrant: 252 tris
- prop_bus_stop: 126 tris
- prop_tree: 264 tris
- prop_parking_meter: 78 tris
- prop_sign_stop: 52 tris
- prop_sign_street_name: 64 tris
- prop_sign_parking: 52 tris
