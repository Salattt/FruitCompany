using System;
using TMPro;
using UnityEngine;

public class CompanyView : MonoBehaviour
{
    [SerializeField] private CompanyPresenter _presenter;
    [SerializeField] private TMP_Text _bananaCount;
    [SerializeField] private TMP_Text _multiplicators;

    private void OnEnable()
    {
        _presenter.BananaCountChanged += OnBananaCountChanged;
        _presenter.MultiplicatorsChanged += OnMultiplicatorsChanged;
    }

    private void OnDisable()
    {
        _presenter.BananaCountChanged -= OnBananaCountChanged;
        _presenter.MultiplicatorsChanged -= OnMultiplicatorsChanged;
    }

    private void OnBananaCountChanged(string bananaCount)
    {
        _bananaCount.text = bananaCount;
    }

    private void OnMultiplicatorsChanged(string multiplicators)
    {
        _multiplicators.text = multiplicators;
    }
}
