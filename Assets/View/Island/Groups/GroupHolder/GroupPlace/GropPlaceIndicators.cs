using TMPro;
using UnityEngine;

public class GropPlaceIndicators : MonoBehaviour
{
    [SerializeField] private TMP_Text _groupName;
    [SerializeField] private TMP_Text _groupAttackIndicator;
    [SerializeField] private TMP_Text _groupDefenseIndicator;
    [SerializeField] private TMP_Text _groupWealthIndicator;

    public void SetUpName(string groupName)
    {
        _groupName.text = groupName;
    }
    
    public void UpdateIndicators(int attack,int defense,int wealth)
    {
        _groupAttackIndicator.text = attack.ToString();
        _groupDefenseIndicator.text = defense.ToString();
        _groupWealthIndicator.text = wealth.ToString();
    }
}
