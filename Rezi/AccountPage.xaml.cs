namespace Rezi;

public partial class AccountPage : ContentPage {
    readonly AccountViewModel vm;

    public AccountPage(AccountViewModel vm) {
        InitializeComponent();
        BindingContext = this.vm = vm;
    }

    protected override void OnAppearing() {
        base.OnAppearing();
        vm.Refresh();
    }
}
