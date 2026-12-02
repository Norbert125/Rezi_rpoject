namespace Rezi;

public partial class AdminPage : ContentPage {
    readonly AdminViewModel vm;

    public AdminPage(AdminViewModel vm) {
        InitializeComponent();
        BindingContext = this.vm = vm;
    }

    protected override void OnAppearing() {
        base.OnAppearing();
        vm.Refresh();
    }
}
