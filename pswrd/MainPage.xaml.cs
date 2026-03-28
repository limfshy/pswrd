namespace pswrd;

public partial class MainPage : ContentPage

{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnShowPasswordChanged(object sender, CheckedChangedEventArgs e)
    {
        bool isVisible = e.Value;

        PasswordEntry.IsPassword = !isVisible;
    }
}