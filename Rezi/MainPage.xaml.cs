namespace Rezi;

public partial class MainPage : ContentPage {
    readonly MainViewModel vm;

    public MainPage(MainViewModel vm) {
        InitializeComponent();
        BindingContext = this.vm = vm;
    }

    // Check the API every time the page is shown.
    protected override async void OnAppearing() {
        base.OnAppearing();
        await vm.CheckApiCommand.ExecuteAsync(null);
    }
}
