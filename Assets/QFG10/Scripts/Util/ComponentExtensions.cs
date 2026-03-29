using UnityEngine;

namespace QFG10
{
    public static class ComponentExtensions
    {
        public static T FindComponent<T>(this GameObject go) where T : Component
        {
            T retval;
            retval = go.GetComponent<T>();
            if (retval == null)
                retval = go.GetComponentInChildren<T>();
            if (retval == null)
                retval = go.GetComponentInParent<T>();
            //if (retval == null)
            //    Debug.LogError($"Component of type {typeof(T)} was not found");

            return retval;
        }

        public static T FindComponent<T>(this Component component) where T : Component
        {
            T retval;
            retval = component.GetComponent<T>();
            if (retval == null)
                retval = component.GetComponentInChildren<T>();
            if (retval == null)
                retval = component.GetComponentInParent<T>();
            //if (retval == null)
            //    Debug.LogError($"Component of type {typeof(T)} was not found");

            return retval;
        }
    }
}