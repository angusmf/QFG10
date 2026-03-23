using UnityEngine;

namespace QFG10
{
    public static class ComponentExtensions
    {
        public static T FindComponent<T>(this GameObject go) where T : Component
        {
            return go.GetComponent<T>()
                ?? go.GetComponentInChildren<T>()
                ?? go.GetComponentInParent<T>();
        }

        public static T FindComponent<T>(this Component component) where T : Component
        {
            return component.GetComponent<T>()
                ?? component.GetComponentInChildren<T>()
                ?? component.GetComponentInParent<T>();
        }
    }
}