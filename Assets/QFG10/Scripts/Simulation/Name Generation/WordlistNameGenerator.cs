using System.Collections.Generic;
using UnityEngine;

namespace QFG10.Simulation.Characters
{
    [CreateAssetMenu(fileName = "WordlistNameGenerator", menuName = "QFG10/Name Generators/Wordlist")]
    public class WordlistNameGenerator : NameGeneratorBase
    {
        [SerializeField] private List<string> adjectives = new();
        [SerializeField] private List<string> nouns = new();

        public override string GenerateName()
        {
            if (adjectives.Count == 0 || nouns.Count == 0)
                return "Unnamed";

            string adj = adjectives[Random.Range(0, adjectives.Count)];
            string noun = nouns[Random.Range(0, nouns.Count)];

            return $"{adj} {noun}";
        }
    }
}