using System;
using System.Collections.Generic;
using UnityEngine;

public class AgentModelController
{
    private AgentGenerator _agentGenerator;
    private int _generateAgentsCount;
    private int _maxAgentsRow;
    private int _currentAgentsRowCount;
    private float _agentUpdateFrequency;
    private float _timer;

    public event Action<List<int>> AgentsGenerated;
    
    public AgentModelController(AgentGenerator agentGenerator,int generateAgentsCount, int maxAgentsRow, float agentUpdateFrequency)
    {
        _agentGenerator = agentGenerator;
        _generateAgentsCount = generateAgentsCount;
        _maxAgentsRow = maxAgentsRow;
        _agentUpdateFrequency = agentUpdateFrequency;
        _currentAgentsRowCount = 0;
        _timer = 0;
    }

    public void AgentsRowDeleted()
    {
        if(_currentAgentsRowCount ==0)
            throw new ArgumentOutOfRangeException(nameof(_currentAgentsRowCount));
        
        _currentAgentsRowCount--;
    }

    public void Update(float deltaTime)
    {
        _timer += deltaTime;

        if (_timer >= _agentUpdateFrequency && _currentAgentsRowCount <= _maxAgentsRow)
        {
            _timer = 0;
            _currentAgentsRowCount++;
            
            AgentsGenerated?.Invoke(_agentGenerator.GenerateAgents(_generateAgentsCount));
        }
    }
}
