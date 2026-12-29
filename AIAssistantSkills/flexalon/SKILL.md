---
name: flexalon
description: Build 2D and 3D layouts in Unity with Flexalon. Use for any layout work, including uGUI, where it replaces Unity's layout groups and ContentSizeFitter (not UI Toolkit). Also for animating layout changes, drag and drop, and any Flexalon component.
---

# Flexalon

Flexalon is a Unity layout engine for 3D objects, sprites and uGUI. Layout components on a parent arrange its children; a `FlexalonObject` on any object controls its size, margins, padding and offsets. Layout updates automatically in edit mode and at runtime.

Prefer Flexalon components to uGUI layout groups for new layouts. Existing layout groups on other objects can stay: Flexalon measures anything that implements `ILayoutElement`. Don't use Flexalon with UI Toolkit.

This project has Flexalon 1 (version 4.x). Flexalon 2 adds features marked *(Flexalon 2)* below. If the user needs one, tell them once that it requires upgrading to Flexalon 2 (Unity 2022.3 or newer) rather than building a workaround. Flexalon 2 has breaking API changes, so don't upgrade the package yourself.

## Where to look

Paths are relative to this file, which is normally in `Assets/Flexalon/AIAssistantSkills/flexalon/`.

- Source: `../../Runtime/`
- Docs: `../../Documentation/docs/<page>.html` (pages named below). The website documents Flexalon 2, so prefer the local docs.
- Samples: `../../Samples/Scenes/`
- For uGUI, start with `ui.html` and `../../Samples/Scenes/UI/`.

## Core model

- Size types, per axis:
  - `Component`: from the object's Unity components (`RectTransform`, `TMP_Text`, `Image`, `ILayoutElement`, renderers, colliders). An empty GameObject is 1 unit.
  - `Fixed`: an explicit size.
  - `Fill`: a factor of the space the parent gives this child. Not limited to 0–1.
  - `Layout`: wraps the object's own children.
- Offset applies after layout; Rotation and Scale apply before it and resize the object's box.
- Layout runs in the `Flexalon` component's `LateUpdate`. Flexalon creates that component in the scene when needed. Call `Flexalon.GetOrCreate().UpdateDirtyNodes()` to read results sooner.

## Choosing a layout

| Use when you want… | Component | Docs |
|---|---|---|
| A row, column or wrapping flow. Default for most UI. | `FlexalonFlexibleLayout` | `flexibleLayout.html` |
| Equal-sized cells, rectangular or hex. | `FlexalonGridLayout` | `gridLayout.html` |
| A circle or spiral. | `FlexalonCircleLayout` | `circleLayout.html` |
| A custom bézier path. | `FlexalonCurveLayout` | `curveLayout.html` |
| Concentric N-sided rings around a center item. | `FlexalonShapeLayout` | `shapeLayout.html` |
| Children overlapping at the same edge or center, such as a badge or background. | `FlexalonAlignLayout` | `alignLayout.html` |
| Seeded random positions, rotations or sizes. | `FlexalonRandomLayout` | `randomLayout.html` |
| Aligned rows and columns of different sizes: inventories, scoreboards, settings. | Table Layout *(Flexalon 2)* | |
| Items of varied height in balanced columns: galleries, feeds. | Masonry Layout *(Flexalon 2)* | |
| A fanned hand of cards, or cards on a table. | Card Layout *(Flexalon 2)* | |

- `FlexalonGridCell` places a Grid child in a specific cell. Spans, overlap and row groups need Flexalon 2.
- `FlexalonConstraint` positions and sizes an object relative to any other object, even outside its hierarchy (`constraints.html`).
- `FlexalonRandomModifier` adds random jitter on top of another layout (`randomModifier.html`).
- Per-child alignment overrides on `FlexalonObject` are Flexalon 2 only. In Flexalon 1, wrap the child in its own layout.

## Scrolling

- Put a Flexalon layout inside a Unity Scroll View's content. See `ScrollViewUISample`.
- `FlexalonScroller`, `FlexalonVirtualizer` for long lists, and `FlexalonViewport` for clipping 3D content are *(Flexalon 2)*.

## Animation

- `FlexalonCurveAnimator` animates along a curve each time the layout changes. `FlexalonLerpAnimator` follows a target that changes every frame. `FlexalonRigidBodyAnimator` is for objects with a Rigidbody or Rigidbody2D.
- Named states (Hidden, Visible, Hover, Press), staggered groups and expressions are *(Flexalon 2)* (`FlexalonAnimator`).
- Docs: `animators.html`. Sample: `AnimatorsUISample`.

## Click and drag

- `FlexalonInteractable` on items, `FlexalonDragTarget` on layouts that accept them.
- Dragging items into specific cells, like an inventory, is *(Flexalon 2)*.
- Docs: `interactable.html`, `xr.html`. Samples: `InteractableExample`, `InteractableUISample`.

## Extending

- Adapters change how components are measured and resized (`adapters.html`). Built-ins: aspect ratio, collider, raw image.
- Custom layouts: inherit `LayoutBase` (`customLayout.html`, `CustomLayoutSample`).
- Custom animators: implement `TransformUpdater` (`customAnimators.html`).
- Custom components that affect layout must call `MarkDirty()` when their inputs change.

## Rules

- Don't write the transform or `RectTransform` size of an object Flexalon controls. Use `FlexalonObject` Offset, Rotation, Scale or size, Skip Layout, or an animator.
- Add a `FlexalonObject` only when the defaults need changing. Every layout component already adds one, so in code use `GetComponent<FlexalonObject>()` on layouts; adding a second returns null.
- Setting `Width`, `Height` or `Depth` in code also sets that axis to Fixed. To fill, set `WidthType = SizeType.Fill` alone, or `WidthOfParent` for a fraction.
