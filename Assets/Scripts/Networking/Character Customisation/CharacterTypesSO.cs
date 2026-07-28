using UnityEngine;

[CreateAssetMenu(menuName = "Character/CharacterType")]
public class CharacterTypesSO : ScriptableObject
{
    public string typeName;
    public Mesh mesh;
    [Header("Hats")]
    public Vector3 hatHeight;
}
