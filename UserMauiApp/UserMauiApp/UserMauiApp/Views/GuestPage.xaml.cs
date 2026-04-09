using UserServiceReference;

namespace UserMauiApp.Views;

public partial class GuestPage : ContentPage
{
    private HabitsList habits;
    public GuestPage()
    {
        InitializeComponent();
        LoadData();
    }

    private async void LoadData()
    {
        habits = await ServiceHelper.Instance.UserService.GetHabitsAsync();

        
        var topSix = habits.Take(6).ToList();

        
        HabitsCollection.ItemsSource = topSix;
    }
}