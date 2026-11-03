using GSCFieldApp.Models;
using GSCFieldApp.ViewModel;
using GSCFieldApp.Services;

namespace GSCFieldApp.Views;


public partial class StationPage : ContentPage
{
    //Localize
    public LocalizationResourceManager LocalizationResourceManager
    => LocalizationResourceManager.Instance; // Will be used for in code dynamic local strings

    public StationPage(StationViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        //After binding context is setup fill pickers
        StationViewModel vm2 = this.BindingContext as StationViewModel;

        if (!vm2.IsLoaded)
        {
            await vm2.FillPickers();
            await vm2.InitModel();
            await vm2.Load(); //In case it is coming from an existing record in field notes

            //Set the title if waypoint
            if (vm2.Station != null && vm2.Station.IsWaypoint)
            {
                this.Title = LocalizationResourceManager["StationPageWaypoint"].ToString();
            }
        }

        EasterEggs ee = new EasterEggs();
        await ee.ShowMosquito(this.StationMainGrid); //Default 4% changes of hitting the easter egg
    }

    /// <summary>
    /// Back door for easter egg.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private async void StationPageSinceLastStationText_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (e != null & e.NewTextValue != string.Empty)
        {
            if (e.NewTextValue.ToLower().Contains("mosquito") || 
                e.NewTextValue.ToLower().Contains("maringouin") || 
                e.NewTextValue.ToLower().Contains("moustique"))
            {
                EasterEggs ee = new EasterEggs();
                await ee.ShowMosquito(this.StationMainGrid, 42); //Default 4% changes of hitting the easter egg
            }
        }
    }
}