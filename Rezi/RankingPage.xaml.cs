namespace Rezi;

public partial class RankingPage : ContentPage {
    readonly RankingViewModel vm;

    public RankingPage(RankingViewModel vm) {
        InitializeComponent();
        BindingContext = this.vm = vm;
    }

    // Fill the filters and the first page once, when the page is first shown.
    protected override async void OnAppearing() {
        base.OnAppearing();
        if (vm.Years.Count == 0)
            await vm.InitAsync();
    }
}
