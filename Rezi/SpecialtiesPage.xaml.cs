namespace Rezi;

public partial class SpecialtiesPage : ContentPage {
    readonly SpecialtiesViewModel vm;

    public SpecialtiesPage(SpecialtiesViewModel vm) {
        InitializeComponent();
        BindingContext = this.vm = vm;
    }

    // Load once when the page is first shown.
    protected override async void OnAppearing() {
        base.OnAppearing();
        if (vm.Years.Count == 0)
            await vm.LoadCommand.ExecuteAsync(null);
    }
}
