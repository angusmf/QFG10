using System;

namespace QFG10.Simulation.Characters.Relationships
{
    /// <summary>
    /// Flags enum so a character can participate in multiple relationship roles simultaneously.
    /// E.g. a dog can be Mountable (by a cat) and Mounter (of a horse) at the same time.
    /// </summary>
    [Flags]
    public enum RelationshipType
    {
        None        = 0,
        Mounter     = 1 << 0,   // Can initiate mounting another character
        Mountable   = 1 << 1,   // Can be mounted by another character
        Follower    = 1 << 2,   // Can follow another character
        Followable  = 1 << 3,   // Can be followed by another character
        Carrier     = 1 << 4,   // Can carry an object
        Carriable   = 1 << 5,   // Can be carried by a character
    }
}
