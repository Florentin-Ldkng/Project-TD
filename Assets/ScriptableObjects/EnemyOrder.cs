using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyOrder", menuName = "Scriptable Objects/EnemyOrder")]
public class EnemyOrder : ScriptableObject
{
    //TODO ADD RANDOMIZER Option
    public List<GameObject> Enemies;
}
