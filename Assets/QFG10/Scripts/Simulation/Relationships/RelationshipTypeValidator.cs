#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using QFG10.Simulation.Relationships;

namespace QFG10.Editor
{
    public class RelationshipTypeValidator : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            var all = AssetDatabase.FindAssets("t:RelationshipType")
                .Select(guid => AssetDatabase.LoadAssetAtPath<RelationshipType>(
                    AssetDatabase.GUIDToAssetPath(guid)));

            var seen = new HashSet<string>();
            foreach (var rt in all)
            {
                if (string.IsNullOrEmpty(rt.Label))
                    throw new BuildFailedException(
                        $"RelationshipType '{rt.name}' has an empty label.");

                if (!seen.Add(rt.Label))
                    throw new BuildFailedException(
                        $"Duplicate RelationshipType label '{rt.Label}'. Labels must be unique.");
            }
        }
    }
}
#endif
