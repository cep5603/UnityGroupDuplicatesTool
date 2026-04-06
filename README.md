# UnityGroupDuplicatesTool

Small Unity tool for grouping duplicate GameObjects in the active scene hierarchy.

---

### Group your dupes!

This tool adds a toolbar tool for grouping together cloned gameobjects in a scene. The purpose of this is to free up hierarchy space and help keep things organized.
- Only groups root objects
- Active scene only

---

### Example:

For instance, you may have a scene with many duplicated objects, like this:
- MyObject
- MyObject (1)
- MyObject (1)
- MyObject (3)
- MyObject (2)

The tool will group all of them, like so:
- Group - MyObject
  - MyObject
  - MyObject (1)
  - MyObject (1)
  - MyObject (3)
  - MyObject (2)

---

### To install:

Simply place the `GroupDuplicatesTool` in Unity project's `Editor` folder. You can then change it however you like to match your preferred behavior.



Unity 6+ (may work in older versions up to a point)
