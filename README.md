# ui_manager

## White glove tutorial gestures

Drag `Prefabs/Components/WhiteGloveTutorialHand.prefab` under a Canvas. Choose the
gesture in its WhiteGloveGesture component before entering play mode, or call:

```csharp
using TwoOneTwoGames.UIManager.Components;

hand.Play(WhiteGloveGesture.Gesture.TouchSlide);
```

Available gestures: Tap, TouchSlide.
The glove shows its back to the player, with the palm toward the screen, and has
a thin black outline and blue cuff. TouchSlide presses one index finger onto the
screen, slides right while maintaining contact, then lifts and resets. The enum keeps
its original serialized values (Tap = 1, TouchSlide = 5) so saved prefabs stay valid.

Two transparent PNG sheets live in `Art/Textures/TutorialHand/WhiteGlove`.
Each has eight frames in a 4-column, 2-row grid, read left to right, top to bottom.
The committed importer metadata slices the original image dimensions into eight
named sprites. Preserve the PNG `.meta` files when moving them between projects.
Textures use uncompressed alpha, bilinear filtering, no mipmaps and no power-of-two resizing.

The two looping clips and controller are in
`Art/Animation/TutorialHandAnimation/WhiteGlove`. Tap lasts 1 second and
TouchSlide 1.25 seconds, fading during its reset. The Animator uses unscaled time, so tutorials can run while paused.
The Image does not intercept input. Resize and position the root RectTransform;
the clips animate only the child Hand image. Position the visible fingertip over
the intended target; the root pivot is the center of the full animation cell.
Existing TutorialHand prefabs are retained for compatibility.

For another project, include this UI Manager module and its normal dependencies,
or export the WhiteGloveTutorialHand prefab with dependencies. The glove component
itself uses only UnityEngine; its prefab also requires Unity UI (UGUI).

Artwork was generated with the built-in image generation tool. Prompt specification:
eight chronological frames in a 4 by 2 grid, transparent background, rounded ivory
glove, blue cuff, thin black outlines, back of hand facing the viewer and palm
toward the screen; Tap taps once, and TouchSlide has one finger pressing and
sliding right, with a small contact ring visible throughout the drag. These are stylized eight-frame animations, not a rigged 3D hand.
