using UI.Views;

namespace UI.Pool
{
    public interface ITastyLabelPool
    {
        TastyLabelView Get();
        void Release(TastyLabelView label);
    }
}
