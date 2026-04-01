using UnityEngine;

namespace QFG10
{
    public static class ComponentExtensions
    {
        public static T FindComponent<T>(this GameObject go) where T : Component
        {
            //return go.transform.root.GetComponentInChildren<T>();
            T retval;
            retval = go.GetComponent<T>();
            if (retval == null)
                retval = go.GetComponentInChildren<T>();
            if (retval == null)
                retval = go.GetComponentInParent<T>();
            if (retval == null && go. transform.parent != null)
                retval = go.transform.parent.GetComponentInChildren<T>();
            //if (retval == null)
                //Debug.LogWarning($"Component of type {typeof(T)} was not found");

            return retval;
        }

        public static T FindComponent<T>(this Component component) where T : Component
        {
            //return component.transform.root.GetComponentInChildren<T>();
            T retval;
            retval = component.GetComponent<T>();
            if (retval == null)
                retval = component.GetComponentInChildren<T>();
            if (retval == null)
                retval = component.GetComponentInParent<T>();
            if (retval == null && component.transform.parent != null)
                retval = component.transform.parent.GetComponentInChildren<T>();
            //if (retval == null)
            //    Debug.LogWarning($"Component of type {typeof(T)} was not found");

            return retval;
        }
    }
}