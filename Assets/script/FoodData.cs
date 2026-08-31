using UnityEngine;

[CreateAssetMenu(fileName = "New Food", menuName = "Shop/Food Data")]
public class FoodData : ScriptableObject
{
    public string foodName;
    public Sprite foodImage;
    [TextArea]
    public string description;
    public int price;
}