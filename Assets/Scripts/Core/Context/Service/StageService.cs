public class StageService
{
    public enum StageState { Lock, Current, Clear }

    private readonly StageCatalog _catalog;

    public StageService(StageCatalog catalog)
    {
        _catalog = catalog;
    }

    public int NextStageID(int id)
    {
        int index = _catalog.GetIndexById(id);
        if (index < 0)
        {
            return -1;
        }

        Stage nextStage = _catalog.GetByIndex(_catalog.CalcIndex(index + 1));
        if (nextStage == null)
        {
            return -1;
        }

        return nextStage.id;
    }

    public StageState GetStageState(int index, int currentStageId)
    {
        int currentIndex = _catalog.GetIndexById(currentStageId);
        int reverseIndex = (_catalog.count - 1) - currentIndex;

        if (reverseIndex > index)
        {
            return StageState.Lock;
        }
        else if (reverseIndex == index)
        {
            return StageState.Current;
        }
        else
        {
            return StageState.Clear;
        }
    }
}