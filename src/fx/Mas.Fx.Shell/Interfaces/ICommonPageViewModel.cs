namespace Mas.Fx.Shell.Interfaces
{
    public interface ICommonPageViewModel<TModel>
    {
        // this interface enables the shell to pass a TModel instance provided by the loaded plugin into a shell-owned ViewModel
        TModel? Model { get; set; }
    }
}
