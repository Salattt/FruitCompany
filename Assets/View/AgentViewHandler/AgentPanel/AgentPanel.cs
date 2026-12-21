using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AgentPanel : MonoBehaviour,IBeginDragHandler,IDragHandler,IEndDragHandler
{
    [SerializeField] private Image _image;
    [SerializeField] private TMP_Text _name;
    [SerializeField] private TMP_Text _description;
    [SerializeField] private GroupFinder _groupFinder;
    
    private RectTransform _rectTransform;
    private RectTransform _rectTransformParent;
    
    public int Id { get; private set; }
    
    public event Action<AgentPanel, PointerEventData, int > DragStarted;
    public event Action<AgentPanel>  DragEnd;
    public event Action<int,int> GroupSelected;
    public event Action<int,int> GroupUnselected;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        _groupFinder.GroupFiend += OnGroupFiended;
        _groupFinder.GroupRemoved +=  OnGroupRemoved;
    }

    private void OnDisable()
    {
        _groupFinder.GroupFiend -= OnGroupFiended;
        _groupFinder.GroupRemoved -=  OnGroupRemoved;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        DragStarted?.Invoke(this,  eventData, transform.GetSiblingIndex());
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_rectTransformParent, eventData.position,
                eventData.pressEventCamera, out var point))
        {
            _rectTransform.localPosition = point;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        DragEnd?.Invoke(this);
    }

    public void SetUp(Sprite sprite,string name,string description,int id)
    {
        _image.sprite = sprite;
        _name.text = name;
        _description.text = description;
        Id = id;
    }

    public void SetUpNewParent(Transform parent)
    {
        _rectTransformParent = parent.GetComponent<RectTransform>();
    }

    private void OnGroupFiended(int islandId,int groupId)
    {
        GroupSelected?.Invoke(islandId,groupId);
    }

    private void OnGroupRemoved(int islandId,int groupId)
    {
        GroupUnselected?.Invoke(islandId,groupId);
    }
}
