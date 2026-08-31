using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopUIController : MonoBehaviour
{
    [SerializeField] private Button firstButton;

    public void SelectFirstButton()
    {
        if (EventSystem.current == null)
            return;

        if (firstButton == null)
            return;

        EventSystem.current.SetSelectedGameObject(null);

        EventSystem.current.SetSelectedGameObject(
            firstButton.gameObject
        );
    }
}