using Unity.VisualScripting;
using UnityEngine;

public class TechTreePresenter : MonoBehaviour
{
    [SerializeField] private TechFactory _factory;
    
    private TechTreeModel  _model;

    public void Prepare()
    {
        _factory.Generate();
        _model = new TechTreeModel(_factory.Models);
    }
}
