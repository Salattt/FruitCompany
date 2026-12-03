using UnityEngine;

public class GroupMenController : MonoBehaviour
{
    private Animator _menAnimator;
    
    private int _relationHash = Animator.StringToHash("Relation");
    
    public void SetUpPrefab(Animator menPrefab)
    {
        _menAnimator = Instantiate(menPrefab, transform);
    }

    public void ChangeRelation(int newRelation)
    {
        _menAnimator.SetInteger(_relationHash, newRelation);
    }
}
