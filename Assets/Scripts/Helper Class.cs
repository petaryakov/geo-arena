using UnityEngine;

public static class HelperClass {
    public static Transform GetChildByTag(Transform parent, string tag) {
        foreach (Transform child in parent.GetComponentsInChildren<Transform>()) {
            if (child.CompareTag(tag)) {
                return child;
            }
        }
        return null; // Not found
    }
}
