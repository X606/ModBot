using HarmonyLib;
using ModLibrary.LevelEditor;
using UnityEngine;

namespace InternalModBot
{
    [HarmonyPatch(typeof(LevelEditorObjectPlacementManager))]
    static class LevelEditorObjectPlacementManager_Patch
    {
        [HarmonyPrefix]
        [HarmonyPatch(nameof(LevelEditorObjectPlacementManager.PlaceObjectInLevelRoot))]
        static bool PlaceObjectInLevelRoot_Prefix(LevelEditorObjectPlacementManager __instance, ref ObjectPlacedInLevel __result, LevelObjectEntry objectPlacedLevelObjectEntry, Transform levelRoot)
        {
            bool hasModName = false;
            bool isMissingObject = false;
            string modName = null;
            string path = objectPlacedLevelObjectEntry.PathUnderResources;

            // try load the prefab
            Transform transform = Resources.Load<Transform>(path);
            if (transform == null)
            {
                string newPath = LevelObjectsLibraryManager.Instance.GetRenamedPath(path);
                if (path != newPath)
                {
                    transform = Resources.Load<Transform>(newPath);
                }
            }

            if (transform == null)
            {
                if (CustomLevelEditorManager.IsPathToCustomObject(path))
                {
                    string[] pathSplit = path.Split('/');
                    if (pathSplit.Length > 4)
                    {
                        modName = pathSplit[3];
                        hasModName = true;
                    }
                }
                else
                {
                    Debug.LogError("PlaceObjectInLevelRoot, Can't find asset: " + objectPlacedLevelObjectEntry.PathUnderResources);
                    __result = null;
                    return false;
                }

                transform = CustomLevelEditorManager.GetMissingObjectTransform();
                isMissingObject = true;
            }

            // instantiate and setup
            Transform instantiatedObject = Object.Instantiate(transform);
            instantiatedObject.SetParent(levelRoot, false);
            if (!objectPlacedLevelObjectEntry.IsSection()) instantiatedObject.gameObject.AddComponent<SectionMember>();

            ObjectPlacedInLevel objectPlacedInLevel = instantiatedObject.GetComponent<ObjectPlacedInLevel>();
            if (objectPlacedInLevel == null) objectPlacedInLevel = instantiatedObject.gameObject.AddComponent<ObjectPlacedInLevel>();

            objectPlacedInLevel.LevelObjectEntry = objectPlacedLevelObjectEntry;
            if (isMissingObject)
            {
                string description;
                if (hasModName)
                {
                    description = $"This object requires \"{modName}\" installed and enabled.\n\n" +
                        $"Try installing the mod or asking around in the discord on how you fix this.\n\n" +
                        $"Full path: \"{path}\"";
                }
                else
                {
                    description = $"Unknown object: \"{path}\"\n\n" +
                        $"Try asking around in the discord on how you fix this.";
                }

                LevelEditorComponentDescription levelEditorComponentDescription = objectPlacedInLevel.gameObject.AddComponent<LevelEditorComponentDescription>();
                levelEditorComponentDescription.Description = description;
            }
            objectPlacedInLevel.Initialize(levelRoot);

            __instance.registerObjectInAllObjectList(objectPlacedInLevel);
            __result = objectPlacedInLevel;

            return false;
        }
    }
}