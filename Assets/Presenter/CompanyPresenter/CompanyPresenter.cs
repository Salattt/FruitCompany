using System;
using UnityEngine;

public class CompanyPresenter : MonoBehaviour
{
    private Company _companyModel;

    public event Action<string> BananaCountChanged;
    public event Action<string> MultiplicatorsChanged;
    
    public void Prepare(ICompanyTechBonuses  bonuses)
    {
        _companyModel = new Company(bonuses.BananaTechMultiplicator,bonuses.BaseBananaProduction,
            bonuses.BananaTimeMultiplicatorBonus,bonuses.BaseBananaTimeMultiplicator,bonuses.BananaProductionFrequency);
        
        SubscribeToModel();
        
        _companyModel.CallEvents();
    }
    
    public void UpdateIslandMultiplicator(float multiplicator)
    {
        _companyModel.UpdateIslandMultiplicator(multiplicator);
    }

    public void UpdateModel(float deltaTime)
    {
        _companyModel.Update(deltaTime);
    }

    private void SubscribeToModel()
    {
        _companyModel.BananaCountChanged += OnBananaCountChanged;
        _companyModel.MultiplicatorsChanged += OnMultiplicatorsChanged;
    }
    
    private void UnsubscribeToModel()
    {
        _companyModel.BananaCountChanged -= OnBananaCountChanged;
        _companyModel.MultiplicatorsChanged -= OnMultiplicatorsChanged;
    }

    private void OnBananaCountChanged(string bananaCount)
    {
        BananaCountChanged?.Invoke(bananaCount);
    }

    private void OnMultiplicatorsChanged(string multilicator)
    {
        MultiplicatorsChanged?.Invoke(multilicator);
    }
}
