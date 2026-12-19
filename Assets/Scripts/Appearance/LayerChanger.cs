using UnityEngine;

public static class LayerChanger
{
    public static void SetLayer(GameObject target, int layer)
    {
        target.layer = layer;

        foreach (Transform child in target.transform)
        {
            SetLayer(child.gameObject, layer);
        }
    }
}
