using UnityEngine;

public class FoodButton : MonoBehaviour
{
    public FoodData food;
    public FoodInspect inspect;

    public void ClickFood()
    {
        Debug.Log("FOOD BUTTON DIKLIK: " + food.foodName);

        if (inspect == null)
        {
            Debug.LogError("FoodInspect belum diisi!");
            return;
        }

        if (food == null)
        {
            Debug.LogError("FoodData belum diisi!");
            return;
        }

        inspect.OpenInspect(food);
    }
}