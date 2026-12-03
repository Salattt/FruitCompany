using UnityEngine;
using UnityEngine.UI;

public class Emblem : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _pecaeEmblemImage; 
    [SerializeField] private SpriteRenderer _warEmblemImage;
    [SerializeField] private SpriteRenderer _unionEmblemImage;

    private SpriteRenderer _activeEmblemImage;
    
    public void ShowPeaceEmblem()
    {
        TryTurnOffActiveEmblem();
        TurnOnEmblem(_pecaeEmblemImage);
    }

    public void ShowWarEmblem()
    {
        TryTurnOffActiveEmblem();
        TurnOnEmblem(_warEmblemImage);
    }

    public void ShowUnionEmblem()
    {
        TryTurnOffActiveEmblem();
        TurnOnEmblem(_unionEmblemImage);
    }
    
    private void TryTurnOffActiveEmblem()
    {
        if(_activeEmblemImage != null)
            _activeEmblemImage.gameObject.SetActive(false);
    }

    private void TurnOnEmblem(SpriteRenderer emblem)
    {
        emblem.gameObject.SetActive(true);
        
        _activeEmblemImage = emblem;
    }
}
