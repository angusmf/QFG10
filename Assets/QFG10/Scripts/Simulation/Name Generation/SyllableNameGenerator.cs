using System.Collections.Generic;
using UnityEngine;

namespace QFG10.Simulation.Characters
{
    [CreateAssetMenu(fileName = "SyllableNameGenerator", menuName = "QFG10/Name Generators/Syllable")]
    public class SyllableNameGenerator : NameGeneratorBase
    {
        [SerializeField] private List<string> prefixes = new();
        [SerializeField] private List<string> middles = new();
        [SerializeField] private List<string> suffixes = new();

        [SerializeField] private int minSyllables = 2;
        [SerializeField] private int maxSyllables = 3;

        public override string GenerateName()
        {
            var parts = new System.Text.StringBuilder();
            int count = Random.Range(minSyllables, maxSyllables + 1);

            for (int i = 0; i < count; i++)
            {
                if (i == 0 && prefixes.Count > 0)
                    parts.Append(prefixes[Random.Range(0, prefixes.Count)]);
                else if (i == count - 1 && suffixes.Count > 0)
                    parts.Append(suffixes[Random.Range(0, suffixes.Count)]);
                else if (middles.Count > 0)
                    parts.Append(middles[Random.Range(0, middles.Count)]);
            }

            // capitalize first letter
            if (parts.Length > 0)
                parts[0] = char.ToUpper(parts[0]);

            return parts.ToString();
        }
    }
}