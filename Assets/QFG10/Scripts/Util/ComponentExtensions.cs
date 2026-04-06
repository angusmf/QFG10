using UnityEngine;
using System.Collections.Generic;

namespace QFG10
{
    public static class ComponentExtensions
    {
        public static T FindComponent<T>(this GameObject go) where T : class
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

            return retval;
        }

        public static T FindComponent<T>(this Component component) where T : class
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

            return retval;
        }

        public static T[] FindComponents<T>(this Component component) where T : class
        {
            return component.transform.root.GetComponentsInChildren<T>();
        }

        public static T[] FindComponents<T>(this GameObject go) where T : class
        {
            return go.transform.root.GetComponentsInChildren<T>();
        }
    }
}