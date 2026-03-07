using UnityEngine;
using Mirror;
using QFG10.Simulation.Characters;

public class QFGNetworkPlayer : NetworkBehaviour
{
    private QFGCharacterController currentCharacter;
    public QFGCharacterController CurrentCharacter;

    public void SetCurrentCharacter(QFGCharacterController currentCharacter)
    {
        this.currentCharacter = currentCharacter;
    }
}
