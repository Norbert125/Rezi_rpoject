namespace Rezi;

public partial class MyScoresPage : ContentPage {
    readonly MyScoresViewModel vm;

    public MyScoresPage(MyScoresViewModel vm) {
        InitializeComponent();
        BindingContext = this.vm = vm;
    }

    // Reload every time: the user may have logged in or out on the Account tab.
    protected override async void OnAppearing() {
        base.OnAppearing();
        await vm.LoadCommand.ExecuteAsync(null);
    }
}
