# Pizza Pier artwork and sound

## Cover

[Cover.png](../../Assets/DotyArcade/Games/PizzaPier/Resources/PizzaPier/Cover.png) is the original 1672 × 941 output of the built-in OpenAI image generation tool. The image was generated from the text below, with no reference art. It is used unchanged as the cover and the widescreen picker splash. The title is part of the illustration. The PNG itself is the source asset. Its SHA-256 digest is `7175c2ff0dde3aba65d271231aca40fd2f836b2d0a4424df6da95b268bb52e09`.

### Final generation prompt

> Use case: stylized-concept. Design a premium, original cozy 3D video game cover for "PIZZA PIER". A full-bleed landscape 16:9 game library illustration. Big, adorable, original orange tabby kitten pizzaiolo, cream muzzle, two round dark shining eyes, three dark orange head stripes, white puffy chef hat between orange ears, little red neckerchief, teal apron, joyfully offering a big beautiful whole pepperoni pizza on a wooden paddle to the viewer. A turquoise ocean pier and red-and-white striped seaside pizzeria awning, bright sunlit blue sky, distant tiny sailboats, sparkling wavelets and colorful triangular bunting. Polished designer toy diorama, tactile smooth forms, delectable golden crust, plump pepperoni, molten cheese and basil leaves, warm bounce light, strong silhouettes, crisp, utterly friendly. Hero on the right half, eyes around the middle height. Set a LARGE highly legible bespoke stacked retro 3D game logo on the left half: exact text “PIZZA” above “PIER” (four letters P I E R). Cream to buttery yellow dimensional round letters, vermilion red extrusion and deep navy shadow, subtle lively tilt. Keep ALL lettering between y=25% and y=74% of the image, and inset 9% from the left, so title remains entirely readable when cropped at top and bottom. Frame the title against calm turquoise. Saturated vacation colors with darker navy accents, uncluttered storybook composition with clear depth and visual hierarchy. No text other than PIZZA PIER. No border, no watermark, no UI or additional logos.

## In-game artwork

All game-specific meshes, colors, characters, props, movement, lighting, particles, HUD icons and screen layouts were authored for this project. The game constructs them locally in [Unity](../../Assets/DotyArcade/Games/PizzaPier/Unity/). [PierMesh](../../Assets/DotyArcade/Games/PizzaPier/Unity/PierMesh.cs) creates the reusable geometry. [PierCharacters](../../Assets/DotyArcade/Games/PizzaPier/Unity/PierCharacters.cs) contains Miso, Mochi and the pier animals. [PierIsland](../../Assets/DotyArcade/Games/PizzaPier/Unity/PierIsland.cs), [PierShops](../../Assets/DotyArcade/Games/PizzaPier/Unity/PierShops.cs) and [PierBoardwalk](../../Assets/DotyArcade/Games/PizzaPier/Unity/PierBoardwalk.cs) contain the buildings and scenery. [Harbor art](../../Assets/DotyArcade/Games/PizzaPier/Unity/PierHarborArt.cs) and [patio and business art](../../Assets/DotyArcade/Games/PizzaPier/Unity/PierDiningArt.cs) add original surfboards, the submarine, a tropical cafe, the seal balancing a ball, four table settings, the catering oven, tip jar, pizza sign and parade float. [PierShowcase](../../Assets/DotyArcade/Games/PizzaPier/Unity/PierShowcase.cs) displays the same geometry on an animated turntable.

The game uses its own [clay, sea and shadow shaders](../../Assets/DotyArcade/Games/PizzaPier/Resources/PizzaPier/), the Arcade's existing Ink drawing API and the fonts already bundled with the host. Unity builds and imports the resources for each target. There are no external models to locate or download.

## Audio

[Quayside and the nine cues](Audio/README.md) were composed and synthesized for this game. The audio folder contains the composition script, verification tool and reproduction instructions.

## Design reference

The brief asked for a pizza-shop management game with frequent rewards and more construction. Pizza Pier uses original characters, setting, artwork, recipes, progression, rules, implementation and audio. It does not contain code, screenshots, music or other materials from the linked game.
