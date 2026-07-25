using UnityEngine;

[CreateAssetMenu(menuName = "Tower Defense/Tower Blueprint")]
public class TowerBlueprint : ScriptableObject
{
    public string towerName;
    public GameObject prefab;
    public int cost;
    public int sellValue;
}
