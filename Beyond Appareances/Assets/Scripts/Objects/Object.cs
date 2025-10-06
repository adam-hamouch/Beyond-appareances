using UnityEngine;

[CreateAssetMenu(fileName = "Object", menuName = "ScriptableObjects/Object", order = 1)]
public class GameObjectData : ScriptableObject
{
    public string objectName;
    public Sprite sprite;
}