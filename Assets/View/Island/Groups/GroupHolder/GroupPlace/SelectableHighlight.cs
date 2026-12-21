using UnityEngine;

public class SelectableHighlight : MonoBehaviour
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private Color _highlightColor = Color.yellow;

    private Material _material;
    private Color _originalColor;

    public void SetUp()
    {
        _material = _renderer.material;
        _originalColor = _material.color;
    }

    public void SetHighlight(bool enabled)
    {
        _material.color = enabled ? _highlightColor : _originalColor;
    }
}