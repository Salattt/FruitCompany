public class Peace : RelationStatus
{
    public Peace()
    {
        StatusNumber = 1;
    }
    
    public override bool IsInWar()
    {
        return false;
    }

    public override bool IsInUnion()
    {
        return false;
    }

    public override int GetStatusNumber()
    {
        return StatusNumber;
    }
}
